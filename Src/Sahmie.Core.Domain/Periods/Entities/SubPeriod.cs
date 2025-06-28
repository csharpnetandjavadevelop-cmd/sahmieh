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
                throw new DomainException("بازه تاریخی غیر مجاز است");
            if (parameters.PeriodId <= 0)
                throw new DomainException("دروه گفته شده غیر مجاز است");

            var titleVo = new Title(parameters.Title);
            var descVo = new Title(parameters.Description);
            return new SubPeriod(parameters.FromDate, parameters.ToDate, titleVo, descVo, parameters.PeriodId);
        }

        public Sarfasl AddSarfasl(SarfaslCreateParamter parameters)
        {
            if (parameters.SubPeriodId != Id)
                throw new DomainException("زیر دوره انتخابی صحیح نمباشد");

            var sarfasl = Sarfasl.Create(parameters);
            if (sarfasl.CreatedDate < FromDate || sarfasl.CreatedDate > ToDate)
                throw new DomainException("سرفصل باید در محدوده تاریخی زیر دوره باشد");

            if (_sarfasls.Any(s => s.Title.Value == sarfasl.Title.Value))
                throw new DomainException("نام سرفصل باید یکتا باشد");

            _sarfasls.Add(sarfasl);
            return sarfasl;
        }

        public bool OverlapsWith(SubPeriod other) =>
            FromDate < other.ToDate && other.FromDate < ToDate;
    }
}
