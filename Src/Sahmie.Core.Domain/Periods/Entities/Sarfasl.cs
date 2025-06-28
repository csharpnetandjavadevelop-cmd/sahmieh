using Maad.Core.Domain.Entities;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Periods.Enums;
using Sahmie.Core.Domain.Periods.Parameters;

namespace Sahmie.Core.Domain.Periods.Entities
{
    public class Sarfasl : Entity
    {
        public long SubPeriodId { get; private set; }
        public Title Title { get; private set; }
        public long OrganId { get; private set; }
        public bool IsActive { get; private set; }
        public int SahmiehCount { get; private set; }
        public long UserId { get; private set; }
        public TypeRegister TypeRegistry { get; private set; }
        public int NotDispatchYears { get; private set; }
        public long? KargruopId { get; private set; }
        public DateTime CreatedDate { get; } = DateTime.UtcNow;
        private readonly List<OrganSarfales> _organSarfasls = new();
        public IReadOnlyCollection<OrganSarfales> OrganSarfasls => _organSarfasls.AsReadOnly();

        private Sarfasl(long subPeriodId,
                        Title title,
                        long organId,
                        bool isActive,
                        int sahmiehCount,
                        long userId,
                        TypeRegister typeRegistry,
                        int notDispatchYears,
                        long? kargruopId)
        {
            SubPeriodId = subPeriodId;
            Title = title;
            OrganId = organId;
            IsActive = isActive;
            SahmiehCount = sahmiehCount;
            UserId = userId;
            TypeRegistry = typeRegistry;
            NotDispatchYears = notDispatchYears;
            KargruopId = kargruopId;
        }

        public static Sarfasl Create(SarfaslCreateParamter parameters)
        {
            if (parameters.SahmiehCount <= 0)
                throw new DomainException("تعداد سهمیه باید مثبت باشد");

            var titleVo = new Title(parameters.Title);
            return new Sarfasl(parameters.SubPeriodId, titleVo, parameters.OrganId, parameters.IsActive, parameters.SahmiehCount, parameters.UserId, parameters.TypeRegistry, parameters.NotDispatchYears, parameters.KargruopId);
        }

        public OrganSarfales AddOrganSarfasl(OrganSarfaslCreateParamter parameters)
        {
            var organSarfasl = OrganSarfales.Create(parameters);

            if (GetAllocatedCount() + organSarfasl.SahmiehCount > SahmiehCount)
                throw new DomainException("تعداد  سهمیه تخصیصی  به ارگان نباید بیشتر تعداد سهمیه سرفصل باشد");

            if (_organSarfasls.Any(a => a.OrganId == organSarfasl.OrganId && a.ProvinceId == organSarfasl.ProvinceId))
                throw new DomainException("به این ارگان و استان سهمیه تخصیص یافته است");

            _organSarfasls.Add(organSarfasl);
            return organSarfasl;
        }

        private int GetAllocatedCount() => _organSarfasls.Sum(a => a.SahmiehCount);
    }
}
