using CompletionInfo.Core.Domain.Common.DomainBusiness;
using CompletionInfo.Core.Domain.Common.Translators;
using Maad.Core.Domain.Entities;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Periods.Enums;
using Sahmie.Core.Domain.Periods.Parameters;
namespace Sahmie.Core.Domain.Periods.Entities
{
    public class Period : AggregateRoot
    {
        public DateTime FromDate { get; private set; }
        public DateTime ToDate { get; private set; }
        public Title Title { get; private set; }
        public PeriodType Type { get; private set; }
        private readonly List<SubPeriod> _subPeriods = new();
        public IReadOnlyCollection<SubPeriod> SubPeriods => _subPeriods.AsReadOnly();

        private Period(DateTime fromDate, DateTime toDate, Title title, PeriodType type)
        {
            FromDate = fromDate;
            ToDate = toDate;
            Title = title;
            Type = type;
        }

        public static DomainBusinessResult<Period> Create(PeriodCreateParamter parameters)
        {
            DomainBusinessResult<Period> businessResult = new();

            if (parameters.FromDate > parameters.ToDate)
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_FORM_VALUE_GREATER_THAN_TO_VALUE, TranslatorKeys.PeriodToDate, TranslatorKeys.PeriodFromDate);

            if (string.IsNullOrWhiteSpace(parameters.Title))
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.PeriodTitle);

            if (!businessResult.IsSuccess)
                return businessResult;

            businessResult.Result = new Period(parameters.FromDate, parameters.ToDate, Title.FromString(parameters.Title), parameters.Type);
            return businessResult;
        }

        public DomainBusinessResult<SubPeriod> AddSubPeriod(SubPeriodCreateParamter parameters)
        {
            DomainBusinessResult<SubPeriod> businessResult = new();

            if (parameters.PeriodId != Id)
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(parameters.PeriodId));


            if (parameters.FromDate < FromDate || parameters.ToDate > ToDate)
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_VALUE_BETWEEN, TranslatorKeys.SubPeriodDuration, TranslatorKeys.PeriodFromDate, TranslatorKeys.PeriodToDate);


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
    }

}
