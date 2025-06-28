using CompletionInfo.Core.Domain.Common.DomainBusiness;
using CompletionInfo.Core.Domain.Common.Translators;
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
        public long ManagerUserId { get; private set; }
        public long SarfaslId { get; private set; }

        private OrganSarfales(long organId,
                              long provinceId,
                              int sahmiehCount,
                              long managerUserId,
                              long sarfaslId)
        {
            OrganId = organId;
            ProvinceId = provinceId;
            SahmiehCount = sahmiehCount;
            ManagerUserId = managerUserId;
            SarfaslId = sarfaslId;
        }

        public static DomainBusinessResult<OrganSarfales> Create(OrganSarfaslCreateParamter parameters)
        {
            DomainBusinessResult<OrganSarfales> businessResult = new();

            if (parameters.SahmiehCount <= 0)
            {
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_FORM_VALUE_GREATER_THAN_TO_VALUE,TranslatorKeys.OrganSarfaslSahmiehCount, "0");
                return businessResult;
            }

            businessResult.Result=  new OrganSarfales(parameters.OrganId, parameters.ProvinceId, parameters.SahmiehCount, parameters.managerUserId, parameters.SarfaslId);
            return businessResult;
        }

        public DomainBusinessResult UpdateSahmiehCount(OrganSarfalUpdateSahmieCountParameter updateSahmieCountParameter)
        {
            DomainBusinessResult businessResult = new();

            if (updateSahmieCountParameter.newCount <= 0)
            {
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_FORM_VALUE_GREATER_THAN_TO_VALUE, TranslatorKeys.OrganSarfaslSahmiehCount, "0");
                return businessResult;

            }

            SahmiehCount = updateSahmieCountParameter.newCount;
            return businessResult;
        }
    }
}
