using Maad.Core.Domain.Entities;

namespace Sahmie.Core.Domain.Users.Entities
{
    public class UsersInRole : Entity
    {
        public long RoleId { get; private set; }
        public long UserId { get; private set; }

        public UsersInRole(long userId, long roleId)
        {
            UserId = userId;
            RoleId = roleId;
        }

        private UsersInRole()
        {
        }

        public static UsersInRole Create(long userId, long roleId)
        {
            return new UsersInRole(userId, roleId);
        }
    }

}
