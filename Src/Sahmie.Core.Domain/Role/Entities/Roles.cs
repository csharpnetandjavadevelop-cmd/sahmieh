using Maad.Core.Domain.Entities;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Role.Parameters;

namespace Sahmie.Core.Domain.Role.Entities
{
    public class Roles : AggregateRoot
    {
        public Title Name { get; private set; }
        public Title Description { get; private set; }

        private Roles(Title name,Title description)
        {
            Name = name;
            Description = description;
        }

        public static Roles Create(RoleCreateParamter parameters)
        {
            if (string.IsNullOrWhiteSpace(parameters.RoleName))
                throw new DomainException("Role name is required");
            var nameVo = new Title(parameters.RoleName);
            var desc = new Title(parameters.Description);
            return new Roles(nameVo, desc);
        }
    }
}
