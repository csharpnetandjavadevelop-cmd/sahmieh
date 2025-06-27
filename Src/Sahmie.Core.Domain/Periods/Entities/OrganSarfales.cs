using Maad.Core.Domain.Entities;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Periods.Parameters;

namespace Sahmie.Core.Domain.Periods.Entities
{
    public class OrganSarfales : Entity
    {
        public long OrganId { get; private set; }
        public long ProvinceId { get; private set; }
        public int SahmiehCount { get; private set; }
        public long UserId { get; private set; }
        public long SarfaslId { get; private set; }

        private OrganSarfales(long organId,
                              long provinceId,
                              int sahmiehCount,
                              long userId,
                              long sarfaslId)
        {
            OrganId = organId;
            ProvinceId = provinceId;
            SahmiehCount = sahmiehCount;
            UserId = userId;
            SarfaslId = sarfaslId;
        }

        public static OrganSarfales Create(OrganSarfaslCreateParamter parameters)
        {
            if (parameters.SahmiehCount <= 0)
                throw new DomainException("Sahmieh count must be positive");

            return new OrganSarfales(parameters.OrganId, parameters.ProvinceId, parameters.SahmiehCount, parameters.UserId, parameters.SarfaslId);
        }

        public void UpdateSahmiehCount(OrganSarfalUpdateSahmieCountParameter updateSahmieCountParameter)
        {
            if (updateSahmieCountParameter.newCount <= 0)
                throw new DomainException("Sahmieh count must be positive");
            SahmiehCount = updateSahmieCountParameter.newCount;
        }
    }
}
