using Maad.Core.Domain.Data;
using Sahmie.Core.Contract.Exceptions.DomainServices.GetExceptionGraph;
using Sahmie.Core.Contract.Organs.DomainServices.GetOrganGraph;
using Sahmie.Core.Contract.Organs.DomainServices.GetTypesOrganGraph;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.Contract.Exceptions.Commands
{
    public interface IExceptionCommandRepository : ICommandRepository<Domain.Exceptions.Entities.Exception>
    {
        Task<Domain.Exceptions.Entities.Exception?> GetGraph(GetExceptionGraphInputModel model); 
    }
}
