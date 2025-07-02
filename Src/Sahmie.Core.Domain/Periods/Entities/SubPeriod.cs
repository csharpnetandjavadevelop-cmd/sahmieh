using CompletionInfo.Core.Domain.Common.DomainBusiness;
using CompletionInfo.Core.Domain.Common.Translators;
using Maad.Core.Domain.Entities;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Periods.Parameters;

namespace Sahmie.Core.Domain.Periods.Entities
{
    public class SubPeriod : Entity
    {
        public DateTime FromDate { get; private set; }
        public DateTime ToDate { get; private set; }
        public Title Title { get; private set; }
        public Description Description { get; private set; }
        public long PeriodId { get; private set; }
        private readonly List<Sarfasl> _sarfasls = new();
        public IReadOnlyCollection<Sarfasl> Sarfasls => _sarfasls.AsReadOnly();


        public SubPeriod(SubPeriodCreateParameter parameter /*DateTime fromDate, DateTime toDate, Title title, Description description, long periodId*/)
        {
            FromDate = parameter.FromDate;
            ToDate = parameter.ToDate;
            Title = Title.FromString(parameter.Title.Trim());
            Description = Description.FromString(parameter.Description);
            PeriodId = parameter.PeriodId;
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

        public DomainBusinessResult<Sarfasl> AddSarfasl(SarfaslCreateParamter parameters)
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

        public bool OverlapsWith(SubPeriod other) =>
            FromDate < other.ToDate && other.FromDate < ToDate;

        public void update(SubPeriodUpdateParameter parameter)
        {
            FromDate= parameter.FromDate;
            ToDate= parameter.ToDate;
            Title = parameter.Title;
            Description = parameter.Description;
        }

    }
}
