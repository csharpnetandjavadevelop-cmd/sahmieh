using CompletionInfo.Core.Domain.Common.DomainBusiness;
using CompletionInfo.Core.Domain.Common.Translators;
using CompletionInfo.Core.Domain.Common.ValueObjects.PersonNames;
using CompletionInfo.Core.Domain.Common.ValueObjects.Phones;
using Maad.Core.Domain.Entities;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.SahmiehCert.Entities;
using Sahmie.Core.Domain.Users.Entities;
using Sahmie.Core.Domain.Users.Parameters;

namespace Sahmie.Core.Domain.Users
{

    public class User : AggregateRoot
    {
        public NationalCode NationalCode { get; private set; }
        public FullName FullName { get; private set; }
        public Mobile MobileNo { get; private set; }
        public long ManegmentPanelUserId { get; private set; }
        public long ProvinceId { get; private set; }
        public long KargozarNoUmrah { get; private set; }
        public long KargozarNoHaj { get; private set; }
        private readonly List<UsersInRole> _roles = new();
        public IReadOnlyCollection<UsersInRole> Roles => _roles.AsReadOnly();

        private User(NationalCode nationalCode,
                     FullName fullName,
                     Mobile mobileNo,
                     long manegmentPanelUserId,
                     long provinceId,
                     long kargozarNoUmrah,
                     long kargozarNoHaj)
        {
            NationalCode = nationalCode;
            FullName = fullName;
            MobileNo = mobileNo;
            ManegmentPanelUserId = manegmentPanelUserId;
            ProvinceId = provinceId;
            KargozarNoUmrah = kargozarNoUmrah;
            KargozarNoHaj = kargozarNoHaj;
        }

        public static DomainBusinessResult<User> Create(UserCreateParamter parameters)
        {
            DomainBusinessResult<User> businessResult = new();

            if (string.IsNullOrWhiteSpace(parameters.NationalCode))
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.NationalCode);

            if (string.IsNullOrWhiteSpace(parameters.FirstName))
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.FirstName);

            if (string.IsNullOrWhiteSpace(parameters.LastName))
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.LastName);

            if (!Mobile.IsMobileNumber(parameters.MobileNumber))
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.MobileNo);


            if (!businessResult.IsSuccess)
                return businessResult;

            var mobile = new Mobile(parameters.MobileNumber);

              businessResult.Result =   new User(NationalCode.FromString(parameters.NationalCode), FullName.FromString(parameters.FirstName,parameters.LastName), mobile, parameters.ManegmentPanelUserId, parameters.ProvinceId, parameters.KargozarNoUmrah, parameters.KargozarNoHaj);
            return businessResult;
        }

        public DomainBusinessResult<UsersInRole> AssignRole(long roleId)
        {
            DomainBusinessResult<UsersInRole> businessResult = new();
            if (_roles.Any(r => r.RoleId == roleId))
            {
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_UserHasThisRole);
                return businessResult;
            }

            var userRole = UsersInRole.Create(Id, roleId);

            _roles.Add(userRole);
            businessResult.Result = userRole;
            return businessResult;
        }
    }
}
