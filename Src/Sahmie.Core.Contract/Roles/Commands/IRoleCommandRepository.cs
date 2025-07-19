using Maad.Core.Domain.Data;
using Sahmie.Core.Contract.Organs.DomainServices.GetOrganGraph;
using Sahmie.Core.Domain.Common.DomainBusiness; 
using Sahmie.Core.Domain.Role.Entities;
using Sahmie.Core.Domain.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.Contract.Roles.Commands
{
    public interface IRoleCommandRepository : ICommandRepository<Sahmie.Core.Domain.Role.Entities.Role>
    {

    }
}
