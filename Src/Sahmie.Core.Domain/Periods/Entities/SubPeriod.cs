using Maad.Core.Domain.Entities;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Periods.Parameters;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sahmie.Core.Domain.Periods.Entities
{
    public class SubPeriod : Entity
    {
        public DateTime FromDate { get; private set; }
        public DateTime ToDate { get; private set; }
        public Title Title { get; private set; }
        public Description Description { get; private set; }
        public long PeriodId { get; private set; }
        public bool IsDeleted { get; private set; }
        private readonly List<Sarfasl> _sarfasls = new();
        public IReadOnlyCollection<Sarfasl> Sarfasls => _sarfasls.AsReadOnly();


        public SubPeriod(SubPeriodCreateParameter parameter /*DateTime fromDate, DateTime toDate, Title title, Description description, long periodId*/)
        {
            FromDate = parameter.FromDate;
            ToDate = parameter.ToDate;
            Title = Title.FromString(parameter.Title.Trim());
            Description = Description.FromString(parameter.Description);
            PeriodId = parameter.PeriodId;
            IsDeleted = false;
        }

        private SubPeriod()
        {
        }

        public static DomainBusinessResult<SubPeriod> Create(SubPeriodCreateParameter parameters)
        {
            DomainBusinessResult<SubPeriod> businessResult = new();

            if (parameters.FromDate > parameters.ToDate)
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_FORM_VALUE_GREATER_THAN_TO_VALUE, TranslatorKeys.SubPeriodToDate, TranslatorKeys.SubPeriodFromDate);

            if (parameters.PeriodId <= 0)
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.PeriodId);

            businessResult.Result = new SubPeriod(parameters /*parameters.FromDate, parameters.ToDate, Title.FromString(parameters.Title.Trim()), Description.FromString(parameters.Description), parameters.PeriodId*/);
            return businessResult;
        }

        public DomainBusinessResult<Sarfasl> AddSarfasl(SarfaslCreateParameter parameters)
        {
            DomainBusinessResult<Sarfasl> businessResult = new();
            if (parameters.SubPeriodId != Id)
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.SubPeriodId);

            if (_sarfasls.Any(s => s.Title.Value.Trim() == parameters.Title.Trim()))
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_MUST_BE_UNIQUE, TranslatorKeys.SarfaslTitle);

            if (!businessResult.IsSuccess)
                return businessResult;

            var sarfaslResult = Sarfasl.Create(parameters);
            var sarfasl = sarfaslResult.Result ?? throw new ArgumentNullException(nameof(Sarfasl));


            _sarfasls.Add(sarfasl);
            return sarfaslResult;
        }

        public DomainBusinessResult<Sarfasl> UpdateSarfasl(SarfaslUpdateParameter parameters)
        {
            DomainBusinessResult<Sarfasl> businessResult = new();
            if (parameters.SubPeriodId != Id)
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.SubPeriodId);

            if (_sarfasls.Any(s => s.Title.Value.Trim() == parameters.Title.Trim() && s.Id != parameters.Id))
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_MUST_BE_UNIQUE, TranslatorKeys.SarfaslTitle);

            if (!businessResult.IsSuccess)
                return businessResult;

            var sarfasl = _sarfasls.Single(s => s.Id == parameters.Id);

            var sarfaslResult = sarfasl.Update(parameters);
            //var res = sarfaslResult.Result ?? throw new ArgumentNullException(nameof(Sarfasl));
            if (!sarfaslResult.IsSuccess)
                return sarfaslResult;

            return sarfaslResult;
        }

        public bool OverlapsWith(SubPeriod other) =>
            FromDate < other.ToDate && other.FromDate < ToDate;

        public void update(SubPeriodUpdateParameter parameter)
        {
            FromDate = parameter.FromDate;
            ToDate = parameter.ToDate;
            Title = parameter.Title;
            Description = parameter.Description;
        }

        public DomainBusinessResult UpdateOrganSarfasl(OrganSarfaslUpdateParameter parameters)
        {
            DomainBusinessResult businessResult = new();
            if (parameters.SubPeriodId != Id)
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.SubPeriodId);

            if (!_sarfasls.Any(s => s.Id == parameters.SarfaslId))
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.SarfaslId);

            if (!businessResult.IsSuccess)
                return businessResult;


            var sarfasl = _sarfasls.Single(s => s.Id == parameters.SarfaslId);

            var sarfaslResult = sarfasl.UpdateOrganSarfasl(parameters);
            var res = sarfaslResult ?? throw new ArgumentNullException(nameof(Sarfasl));

            return sarfaslResult;
        }

         public void Delete()
        {
            IsDeleted = true;
        }
    }
}
