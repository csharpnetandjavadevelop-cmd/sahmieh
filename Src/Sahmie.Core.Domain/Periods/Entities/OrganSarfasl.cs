using Maad.Core.Domain.Entities;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Periods.Parameters;

namespace Sahmie.Core.Domain.Periods.Entities
{
    public class OrganSarfasl : Entity
    {
        public long OrganId { get; private set; }
        public long ProvinceId { get; private set; }
        public int SahmiehCount { get; private set; }
        public long ManagerUserId { get; private set; }
        public long SarfaslId { get; private set; }
        public bool IsDeleted { get; private set; }

        private OrganSarfasl(long organId,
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
            IsDeleted = false;
        }

        public static DomainBusinessResult<OrganSarfasl> Create(OrganSarfaslCreateParameter parameters)
        {
            DomainBusinessResult<OrganSarfasl> businessResult = new();

            if (parameters.SahmiehCount <= 0)
            {
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_FORM_VALUE_GREATER_THAN_TO_VALUE, TranslatorKeys.OrganSarfaslSahmiehCount, "0");
                return businessResult;
            }

            businessResult.Result = new OrganSarfasl(parameters.OrganId, parameters.ProvinceId, parameters.SahmiehCount, parameters.ManagerUserId, parameters.SarfaslId);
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

        public DomainBusinessResult Update(OrganSarfaslUpdateParameter parameters)
        {
            DomainBusinessResult businessResult = new();

            if (parameters.SahmiehCount <= 0)
            {
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_FORM_VALUE_GREATER_THAN_TO_VALUE, TranslatorKeys.OrganSarfaslSahmiehCount, "0");
                return businessResult;
            }

            OrganId = parameters.OrganId;
            //ProvinceId = parameters.ProvinceId;
            SahmiehCount = parameters.SahmiehCount;
            ManagerUserId = parameters.ManagerUserId;

            return businessResult;
        }

        public void Delete()
        {
            IsDeleted = true;
        }
    }
}
