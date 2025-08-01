using Maad.Core.Domain.Entities;
using Maad.Core.Domain.Exceptions;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Maad.Infra.Data.MaadAttribute;
using Microsoft.VisualBasic;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Periods.Enums;
using Sahmie.Core.Domain.Periods.Parameters;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata;
namespace Sahmie.Core.Domain.Periods.Entities
{
    //[LogicallyDeleted(softdelete: true)]
    public class Period : AggregateRoot
    {
        public DateTime FromDate { get; private set; }
        public DateTime ToDate { get; private set; }
        public Title Title { get; private set; }
        public PeriodType Type { get; private set; }
        public int Year { get; private set; }
        public bool IsDeleted { get; private set; }
        private readonly List<SubPeriod> _subPeriods = new();
        public IReadOnlyCollection<SubPeriod> SubPeriods => _subPeriods.AsReadOnly();

        public Period(PeriodCreateParameter parameter)
        {
            FromDate = parameter.FromDate;
            ToDate = parameter.ToDate;
            Title = Title.FromString(parameter.Title);
            Type = parameter.Type;
            Year = parameter.Year;
            IsDeleted = false;
        }

        private Period() { }

        public void Update(PeriodUpdateParameter parameter)
        {
            FromDate = parameter.FromDate;
            ToDate = parameter.ToDate;
            Title = Title.FromString(parameter.Title);
            Type = (PeriodType)parameter.Type;
            Year = parameter.Year;
        }

        public void Delete()
        {
            IsDeleted = true;
        }

        public static DomainBusinessResult<Period> Create(PeriodCreateParameter parameters)
        {
            DomainBusinessResult<Period> businessResult = new();

            if (parameters.FromDate > parameters.ToDate)
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_FORM_VALUE_GREATER_THAN_TO_VALUE, TranslatorKeys.PeriodToDate, TranslatorKeys.PeriodFromDate);

            if (string.IsNullOrWhiteSpace(parameters.Title))
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.PeriodTitle);

            if (!businessResult.IsSuccess)
                return businessResult;

            businessResult.Result = new Period(parameters);
            return businessResult;
        }

        public DomainBusinessResult<SubPeriod> AddSubPeriod(SubPeriodCreateParameter parameters)
        {
            DomainBusinessResult<SubPeriod> businessResult = new();

            if (parameters.PeriodId != Id)
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(parameters.PeriodId));


            if (parameters.FromDate < FromDate || parameters.ToDate > ToDate)
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_VALUE_BETWEEN, TranslatorKeys.SubPeriodDuration, TranslatorKeys.PeriodFromDate, TranslatorKeys.PeriodToDate);

            titleExists(parameters.Title);

            if (!businessResult.IsSuccess)
                return businessResult;

            var newSubPeriodResult = SubPeriod.Create(parameters);

            var newSubPeriod = newSubPeriodResult.Result ?? throw new ArgumentNullException(nameof(SubPeriod));

            if (_subPeriods.Any(sp => sp.OverlapsWith(newSubPeriod)))

            {
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_Overlaps_WithAnotherSubPeriod);
                return businessResult;
            }

            _subPeriods.Add(newSubPeriod);

            businessResult.Result = newSubPeriod;
            return businessResult;
        }

        //public SubPeriod addSubPeriod(SubPeriodCreateParameter parameter)
        //{
        //    titleExists(parameter.Title);
        //    var subPeriod = new SubPeriod(parameter);
        //    _subPeriods.Add(subPeriod);
        //    return subPeriod;
        //}

        private void titleExists(string title, long id = 0)
        {
            if (id != 0 && !_subPeriods.Any(c => c.Id == id))
                throw new InvalidEntityStateException(TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, nameof(id));

            if (_subPeriods.Any(x => x.Title == title && (id == 0 || x.Id != id)))
                throw new InvalidEntityStateException(TranslatorKeys.VALIDATION_ERROR_MUST_BE_UNIQUE, nameof(title));
        }

        public DomainBusinessResult<SubPeriod> updateSubPeriod(SubPeriodUpdateParameter parameter)
        {
            DomainBusinessResult<SubPeriod> businessResult = new();
            titleExists(parameter.Title, parameter.id);
            var subPeriod = _subPeriods.Single(x => x.Id == parameter.id);

            if (subPeriod == null)
            {
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.SubPeriod);
                return businessResult;
            }

            subPeriod.update(parameter);
            businessResult.Result = subPeriod;
            return businessResult;

        }

        public DomainBusinessResult<Sarfasl> AddSarfasl(SarfaslCreateParameter parameters)
        {
            DomainBusinessResult<Sarfasl> businessResult = new();

            //if (parameters.SubPeriodId != Id)
            //    businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(parameters.SubPeriodId));

            if (!businessResult.IsSuccess)
                return businessResult;

            if (!_subPeriods.Any(sp => sp.Id == parameters.SubPeriodId))

            {
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.SubPeriodId);
                return businessResult;
            }

            SubPeriod subPeriod = _subPeriods.Single(sp => sp.Id == parameters.SubPeriodId);
            if (subPeriod == null)
            {
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.SubPeriod);
                return businessResult;
            }

            businessResult = subPeriod.AddSarfasl(parameters);

            return businessResult;
        }

        public DomainBusinessResult<Sarfasl> updateSarfasl(SarfaslUpdateParameter parameter)
        {
            DomainBusinessResult<Sarfasl> businessResult = new();
            var subPeriod = _subPeriods.Single(x => x.Id == parameter.SubPeriodId);
            if (subPeriod == null)
            {
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.SubPeriod);
                return businessResult;
            }

            businessResult = subPeriod.UpdateSarfasl(parameter);
            return businessResult; 
        }

        public DomainBusinessResult<OrganSarfasl> AddOrganSarfasl(OrganSarfaslCreateParameter parameters)
        {
            DomainBusinessResult<OrganSarfasl> businessResult = new();

            if (parameters.PeriodId != Id)
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(parameters.PeriodId));

            if (!businessResult.IsSuccess)
                return businessResult;

            if (!_subPeriods.Any(sp => sp.Id == parameters.SubPeriodId))

            {
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(parameters.SubPeriodId));
                return businessResult;
            }

            SubPeriod subPeriod = _subPeriods.Single(sp => sp.Id == parameters.SubPeriodId);
            if (subPeriod == null)
            {
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.SubPeriod);
                return businessResult;
            }

            if (!subPeriod.Sarfasls.Any(sp => sp.Id == parameters.SarfaslId))

            {
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(parameters.SarfaslId));
                return businessResult;
            }

            Sarfasl sarfasl = subPeriod.Sarfasls.Single(s => s.Id == parameters.SarfaslId);
            if (sarfasl == null)
            {
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.Sarfasl);
                return businessResult;
            }
            if (sarfasl.OrganSarfasls.Any(s => s.ProvinceId==parameters.ProvinceId))
            {
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_IS_DUPLICATED, TranslatorKeys.OrganSarfasl);
                return businessResult;
            }

            businessResult = sarfasl.AddOrganSarfasl(parameters);

            return businessResult;
        }

        public DomainBusinessResult UpdateOrganSarfasl(OrganSarfaslUpdateParameter parameters)
        {
            DomainBusinessResult businessResult = new();

            if (parameters.PeriodId != Id)
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(parameters.SarfaslId));

            if (!businessResult.IsSuccess)
                return businessResult;

            if (!_subPeriods.Any(sp => sp.Id == parameters.SubPeriodId))

            {
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(parameters.SubPeriodId));
                return businessResult;
            }

            SubPeriod subPeriod = _subPeriods.Single(sp => sp.Id == parameters.SubPeriodId);
            if (subPeriod == null)
            {
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.SubPeriod);
                return businessResult;
            }

            if (!subPeriod.Sarfasls.Any(sp => sp.Id == parameters.SarfaslId))

            {
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(parameters.SarfaslId));
                return businessResult;
            }

            businessResult = subPeriod.UpdateOrganSarfasl(parameters);

            return businessResult;
        }
    }

}
