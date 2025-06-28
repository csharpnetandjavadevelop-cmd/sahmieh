using CompletionInfo.Core.Domain.Common.DomainBusiness;
using CompletionInfo.Core.Domain.Common.Translators;
using Maad.Core.Domain.Entities;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Role.Parameters;

namespace Sahmie.Core.Domain.Role.Entities
{
    public class Roles : AggregateRoot
    {
        public Title Name { get; private set; }
        public Description Description { get; private set; }

        private Roles(Title name, Description description)
        {
            Name = name;
            Description = description;
        }

        public static DomainBusinessResult<Roles> Create(RoleCreateParamter parameters)
        {
            DomainBusinessResult<Roles> businessResult = new();

            if (string.IsNullOrWhiteSpace(parameters.RoleName))
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.RoleTitle);

            if (string.IsNullOrWhiteSpace(parameters.Description))
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.RoleDescription);

            if(businessResult.IsSuccess) 
                return businessResult;


              businessResult.Result=  new Roles(Title.FromString(parameters.RoleName.Trim()), Description.FromString(parameters.Description));
            return businessResult;
        }
    }
}
