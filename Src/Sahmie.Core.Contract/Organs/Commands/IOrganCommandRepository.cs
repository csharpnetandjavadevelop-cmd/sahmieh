using Maad.Core.Domain.Data;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.Contract.Organs.Commands
{
    public interface IOrganCommandRepository : ICommandRepository<Domain.Organs.Entities.Organ>
    {
    }
}
