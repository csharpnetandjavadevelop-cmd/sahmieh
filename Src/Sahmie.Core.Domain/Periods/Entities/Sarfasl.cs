using Maad.Core.Domain.Entities;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Periods.Enums;
using Sahmie.Core.Domain.Periods.Parameters;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sahmie.Core.Domain.Periods.Entities
{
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
        //public long? KargroupId { get; private set; }
        public bool IsFollowParent { get; private set; }
        public bool IsDeleted { get; private set; }
        public bool IsKarevanMandetory { get; private set; }
        private readonly List<OrganSarfasl> _organSarfasls = new();
        public IReadOnlyCollection<OrganSarfasl> OrganSarfasls => _organSarfasls.AsReadOnly();


        private Sarfasl() { }
        public Sarfasl(long subPeriodId,
                        Title title,
                        long organId,
                        bool isActive,
                        int sahmiehCount,
                        long managerUserId,
                        TypeRegister typeRegistry,
                        int notDispatchYears,
                        //long? kargroupId,
                        bool isFollowParent,
                        bool isKarevanMandetory)
        {
            SubPeriodId = subPeriodId;
            Title = title;
            OrganId = organId;
            IsActive = isActive;
            SahmiehCount = sahmiehCount;
            ManagerUserId = managerUserId;
            TypeRegistry = typeRegistry;
            NotDispatchYears = notDispatchYears;
            //KargroupId = kargroupId;
            IsFollowParent = isFollowParent;
            IsKarevanMandetory = isKarevanMandetory;
        }

        public static DomainBusinessResult<Sarfasl> Create(SarfaslCreateParameter parameters)
        {
            DomainBusinessResult<Sarfasl> businessResult = new();
            if (parameters.SahmiehCount <= 0)
            {
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_FORM_VALUE_GREATER_THAN_TO_VALUE, TranslatorKeys.SarfaslSahmiehCount, "0");
                return businessResult;
            }

            businessResult.Result = new Sarfasl(parameters.SubPeriodId, Title.FromString(parameters.Title.Trim()), parameters.OrganId, parameters.IsActive, parameters.SahmiehCount, parameters.managerUserId, (TypeRegister)parameters.TypeRegistry, parameters.NotDispatchYears/*, parameters.KargroupId*/, parameters.IsFollowParent, parameters.IsKarevanMandetory);
            return businessResult;
        }

        public DomainBusinessResult<Sarfasl> Update(SarfaslUpdateParameter parameters)
        {
            DomainBusinessResult<Sarfasl> businessResult = new();

            if (GetAllocatedCount() > parameters.SahmiehCount)
            {
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_Not_MAX_VALUE, TranslatorKeys.OrganSarfaslSahmiehCount, TranslatorKeys.SarfaslSahmiehCount);
                return businessResult;
            }

            if (parameters.SahmiehCount <= 0)
            {
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_FORM_VALUE_GREATER_THAN_TO_VALUE, TranslatorKeys.SarfaslSahmiehCount, "0");
                return businessResult;
            }

            update(parameters);

            return businessResult;
        }

        public void update(SarfaslUpdateParameter parameters)
        {
            Title = Title.FromString(parameters.Title.Trim());
            OrganId = parameters.OrganId;
            IsActive = parameters.IsActive;
            SahmiehCount = parameters.SahmiehCount;
            ManagerUserId = parameters.managerUserId;
            TypeRegistry = (TypeRegister)parameters.TypeRegistry;
            NotDispatchYears = parameters.NotDispatchYears;
            //KargroupId = parameters.KargruopId;
            IsFollowParent = parameters.IsFollowParent;
            IsKarevanMandetory = parameters.IsKarevanMandetory;
        }

        public DomainBusinessResult<OrganSarfasl> AddOrganSarfasl(OrganSarfaslCreateParameter parameters)
        {
            DomainBusinessResult<OrganSarfasl> organSarfaslResult = new();

            if (GetAllocatedCount() > parameters.SahmiehCount)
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

        public DomainBusinessResult UpdateOrganSarfasl(OrganSarfaslUpdateParameter parameters)
        {
            DomainBusinessResult organSarfaslResult = new();

            //if (GetAllocatedCount() > parameters.SahmiehCount)
            //    organSarfaslResult.AddError(TranslatorKeys.VALIDATION_ERROR_Not_MAX_VALUE, TranslatorKeys.OrganSarfaslSahmiehCount, TranslatorKeys.SarfaslSahmiehCount);


            if (_organSarfasls.Any(a => a.OrganId == parameters.OrganId /*&& a.ProvinceId == parameters.ProvinceId*/ && a.Id != parameters.Id))
                organSarfaslResult.AddError(TranslatorKeys.VALIDATION_ERROR_OrganHasOrganSarfasl);


            if (!organSarfaslResult.IsSuccess)
                return organSarfaslResult;

            var organSarfasl = OrganSarfasls.Single(os => os.Id == parameters.Id);
            organSarfaslResult = organSarfasl.Update(parameters);


            if (!organSarfaslResult.IsSuccess)
                return organSarfaslResult;



            var organSarfaslRes = organSarfaslResult ?? throw new ArgumentNullException(nameof(OrganSarfasl));

            return organSarfaslResult;
        }

        public void Delete()
        {
            IsDeleted = true;
        }
    }
}
