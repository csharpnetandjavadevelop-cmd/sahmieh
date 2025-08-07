using Maad.Core.Domain.Entities;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;
using Sahmie.Core.Domain.Organs.Parameters;
using Sahmie.Core.Domain.Users.Parameters;

namespace Sahmie.Core.Domain.Users.Entities
{

    public class User : AggregateRoot
    {
        public NationalCode NationalCode { get; private set; }
        public FullName FullName { get; private set; }
        public Mobile MobileNo { get; private set; }
        public long ManegmentPanelUserId { get; private set; }
        public long ProvinceId { get; private set; }
        public long OrganId { get; private set; }
        private readonly List<UsersInRole> _roles = new();
        public IReadOnlyCollection<UsersInRole> Roles => _roles.AsReadOnly();

        public User(NationalCode nationalCode,
                     FullName fullName,
                     Mobile mobileNo,
                     long manegmentPanelUserId,
                     long provinceId,
                     long organId)
        {
            NationalCode = nationalCode;
            FullName = fullName;
            MobileNo = mobileNo;
            ManegmentPanelUserId = manegmentPanelUserId;
            ProvinceId = provinceId;
            OrganId = organId;
        }

        private User()
        {
        }

        public static DomainBusinessResult<User> Create(UserCreateParameter parameters)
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

            businessResult.Result = new User(NationalCode.FromString(parameters.NationalCode), FullName.FromString(parameters.FirstName, parameters.LastName), mobile, parameters.ManegmentPanelUserId, parameters.ProvinceId, parameters.OrganId);
            return businessResult;
        }

        public DomainBusinessResult<UsersInRole> AssignRole(long roleId)
        {
            DomainBusinessResult<UsersInRole> businessResult = new();
            if (_roles.Any(r => r.RoleId == roleId && !r.IsDeleted))
            {
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_UserHasThisRole);
                return businessResult;
            }

            foreach (var role in _roles.Where(r => !r.IsDeleted)) { role.Delete(); }

            var userRole = UsersInRole.Create(Id, roleId);

            _roles.Add(userRole);
            businessResult.Result = userRole;
            return businessResult;
        }

        public void update(UserUpdateParameter parameters)
        {
            MobileNo = Mobile.FromString(parameters.MobileNumber);
            OrganId = parameters.OrganId;
            ProvinceId = parameters.ProvinceId;
        }

        public void updateUserInRoles(long roleId)
        {
            //_roles.Clear();
            foreach (var usersInRole in Roles)
            {
                usersInRole.Delete();
            }
            var role = new UsersInRole(Id, roleId);
            _roles.Add(role);
        }
    }
}
