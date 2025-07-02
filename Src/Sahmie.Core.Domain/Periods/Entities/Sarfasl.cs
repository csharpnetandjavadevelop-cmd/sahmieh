using CompletionInfo.Core.Domain.Common.DomainBusiness;
using CompletionInfo.Core.Domain.Common.Translators;
using Maad.Core.Domain.Entities;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Maad.Infra.Data.MaadAttribute;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Periods.Enums;
using Sahmie.Core.Domain.Periods.Parameters;

namespace Sahmie.Core.Domain.Periods.Entities
{
    [LogicallyDeleted(softdelete: true, retruninselect: false)]
    public class Sarfasl : Entity
    {
        public long SubPeriodId { get; private set; }
        public Title Title { get; private set; }
        public long OrganId { get; private set; }
        public bool IsActive { get; private set; }
        public int SahmiehCount { get; private set; }
        public long ManagerUserId { get; private set; }
        public TypeRegister TypeRegistry { get; private set; }
        public int NotDispatchYears { get; private set; }
        public long? KargruopId { get; private set; }
        private readonly List<OrganSarfasl> _organSarfasls = new();
        public IReadOnlyCollection<OrganSarfasl> OrganSarfasls => _organSarfasls.AsReadOnly();

        private Sarfasl(long subPeriodId,
                        Title title,
                        long organId,
                        bool isActive,
                        int sahmiehCount,
                        long managerUserId,
                        TypeRegister typeRegistry,
                        int notDispatchYears,
                        long? kargruopId)
        {
            SubPeriodId = subPeriodId;
            Title = title;
            OrganId = organId;
            IsActive = isActive;
            SahmiehCount = sahmiehCount;
            ManagerUserId = managerUserId;
            TypeRegistry = typeRegistry;
            NotDispatchYears = notDispatchYears;
            KargruopId = kargruopId;
        }

        public static DomainBusinessResult<Sarfasl> Create(SarfaslCreateParamter parameters)
        {
            DomainBusinessResult<Sarfasl> businessResult = new();
            if (parameters.SahmiehCount <= 0)
            {
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_FORM_VALUE_GREATER_THAN_TO_VALUE, TranslatorKeys.SarfaslSahmiehCount, "0");
                return businessResult;
            }

              businessResult.Result=  new Sarfasl(parameters.SubPeriodId, Title.FromString(parameters.Title.Trim()), parameters.OrganId, parameters.IsActive, parameters.SahmiehCount, parameters.managerUserId, parameters.TypeRegistry, parameters.NotDispatchYears, parameters.KargruopId);
            return businessResult;
        }

        public DomainBusinessResult<OrganSarfasl> AddOrganSarfasl(OrganSarfaslCreateParamter parameters)
        {
            DomainBusinessResult < OrganSarfasl > organSarfaslResult = new();
            
            if (GetAllocatedCount() + parameters.SahmiehCount > SahmiehCount)
                organSarfaslResult.AddError(TranslatorKeys.VALIDATION_ERROR_Not_MAX_VALUE, TranslatorKeys.OrganSarfaslSahmiehCount, TranslatorKeys.SarfaslSahmiehCount);


            if (_organSarfasls.Any(a => a.OrganId == parameters.OrganId && a.ProvinceId == parameters.ProvinceId))
                organSarfaslResult.AddError(TranslatorKeys.VALIDATION_ERROR_OrganHasOrganSarfasl);


            if (!organSarfaslResult.IsSuccess)
                return organSarfaslResult;


             organSarfaslResult = OrganSarfasl.Create(parameters);


            if (!organSarfaslResult.IsSuccess)
                return organSarfaslResult;



            var organSarfasl = organSarfaslResult.Result ?? throw new ArgumentNullException(nameof(OrganSarfasl));





            _organSarfasls.Add(organSarfasl);

            return organSarfaslResult;
        }

        private int GetAllocatedCount() => _organSarfasls.Sum(a => a.SahmiehCount);
    }
}
