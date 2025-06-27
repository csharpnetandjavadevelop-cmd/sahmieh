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
        public Title Description { get; private set; }
        public long PeriodId { get; private set; }
        private readonly List<Sarfasl> _sarfasls = new();
        public IReadOnlyCollection<Sarfasl> Sarfasls => _sarfasls.AsReadOnly();

        private SubPeriod(DateTime fromDate, DateTime toDate, Title title, Title description, long periodId)
        {
            FromDate = fromDate;
            ToDate = toDate;
            Title = title;
            Description = description;
            PeriodId = periodId;
        }

        public static SubPeriod Create(SubPeriodCreateParamter parameters)
        {
            if (parameters.FromDate >= parameters.ToDate)
                throw new DomainException("Invalid date range");
            if (parameters.PeriodId <= 0)
                throw new DomainException("Invalid PeriodId");

            var titleVo = new Title(parameters.Title);
            var descVo = new Title(parameters.Description);
            return new SubPeriod(parameters.FromDate, parameters.ToDate, titleVo, descVo, parameters.PeriodId);
        }

        public Sarfasl AddSarfasl(SarfaslCreateParamter parameters)
        {
            if (parameters.SubPeriodId != Id)
                throw new DomainException("Invalid SubPeriod reference");

            var sarfasl = Sarfasl.Create(parameters);
            if (sarfasl.CreatedDate < FromDate || sarfasl.CreatedDate > ToDate)
                throw new DomainException("Sarfasl must be created within subperiod dates");

            if (_sarfasls.Any(s => s.Title.Value == sarfasl.Title.Value))
                throw new DomainException("Sarfasl title must be unique within subperiod");

            _sarfasls.Add(sarfasl);
            return sarfasl;
        }

        public bool OverlapsWith(SubPeriod other) =>
            FromDate < other.ToDate && other.FromDate < ToDate;
    }
}
