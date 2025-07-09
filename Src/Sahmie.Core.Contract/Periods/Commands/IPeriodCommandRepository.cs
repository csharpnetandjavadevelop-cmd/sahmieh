using Maad.Core.Domain.Data;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Periods.Entities;
using Sahmie.Core.Domain.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.Contract.Periods.Commands
{
    public interface IPeriodCommandRepository : ICommandRepository<Period>
    {
        Task<Period?> GetGraph(GetPeriodGraphInputModel model);
    }
}
