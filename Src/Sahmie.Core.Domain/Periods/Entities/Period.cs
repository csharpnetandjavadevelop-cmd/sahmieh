using Maad.Core.Domain.Entities;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Periods.Enums;
using Sahmie.Core.Domain.Periods.Parameters;
using Sahmie.Core.Domain.Users.Eventes;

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

        public static Period Create(PeriodCreateParamter parameters)
        {
            if (parameters.FromDate >= parameters.ToDate)
                throw new DomainException("FromDate must be before ToDate");
            if (string.IsNullOrWhiteSpace(parameters.Title))
                throw new DomainException("Title is required");

            var titleVo = new Title(parameters.Title);
            return new Period(parameters.FromDate, parameters.ToDate, titleVo, parameters.Type);
        }

        public SubPeriod AddSubPeriod(SubPeriodCreateParamter parameters)
        {
            if (parameters.PeriodId != Id)
                throw new DomainException("Invalid Period reference");


            if (parameters.FromDate < FromDate || parameters.ToDate > ToDate)
                throw new DomainException("SubPeriod must be within period dates");

            var newSubPeriod = SubPeriod.Create(parameters);
            if (_subPeriods.Any(sp => sp.OverlapsWith(newSubPeriod)))
                throw new DomainException("SubPeriods cannot overlap");

            _subPeriods.Add(newSubPeriod);
            return newSubPeriod;
        }
    }

}
