using Maad.Core.Domain.Entities;
using Maad.Core.Domain.Toolkits.ValueObjects;
using CompletionInfo.Core.Domain.Common.ValueObjects.PersonNames;
using CompletionInfo.Core.Domain.Common.ValueObjects.Phones;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Users.Entities;
using Sahmie.Core.Domain.Users.Eventes;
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

        public static User Create(UserCreateParamter parameters)
        {
            var nationalCodeVo = new NationalCode(parameters.NationalCode);
            var fullNameVo = new FullName(parameters.FirstName, parameters.LastName);
            var mobileVo = new Mobile(parameters.MobileNumber);
            return new User(nationalCodeVo, fullNameVo, mobileVo, parameters.ManegmentPanelUserId, parameters.ProvinceId, parameters.KargozarNoUmrah, parameters.KargozarNoHaj);
        }

        public UsersInRole AssignRole(long roleId)
        {
            if (_roles.Any(r => r.RoleId == roleId))
                throw new DomainException("User already has this role");

            var userRole = UsersInRole.Create(Id, roleId);
            _roles.Add(userRole);
            return userRole;
        }
    }
}
