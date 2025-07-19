using Maad.Core.ApplicationServices.Commands;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;
using Sahmie.Core.Domain.Organs.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.Users.Commands.UserInRoles.CreateUserInRole
{
    public class CreateUserInRoleCommand : ICommand<long>
    { 
        public long UserId { get; set; }
        public long RoleId { get; set; } 
    }
}
