using Maad.Core.Domain.Entities;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Roles.Parameters;

namespace Sahmie.Core.Domain.Roles.Entities
{
    public class Role : AggregateRoot
    {
        public Title Name { get; private set; }
        public Description Description { get; private set; }

        public Role(Title name, Description description)
        {
            Name = name;
            Description = description;
        }

        private Role()
        {
        }

        public static DomainBusinessResult<Role> Create(RoleCreateParamter parameters)
        {
            DomainBusinessResult<Role> businessResult = new();

            if (string.IsNullOrWhiteSpace(parameters.RoleName))
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.RoleTitle);

            if (string.IsNullOrWhiteSpace(parameters.Description))
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.RoleDescription);

            if (businessResult.IsSuccess)
                return businessResult;


            businessResult.Result = new Role(Title.FromString(parameters.RoleName.Trim()), Description.FromString(parameters.Description));
            return businessResult;
        }
    }
}
