using Maad.Core.Domain.Data;
using Sahmie.Core.RequestResponce.Organs.Queries.Organs.GetOrganByTitle;
using Sahmie.Core.RequestResponce.Periods.Queries.Periods.GetPeriodByTitle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.Contract.Periods.Queries
{
    public interface IPeriodQueryRepository : IQueryRepository
    {
        Task<GetPeriodByTitleResponse> GetPeriodByTitleAsync(string title);
    }
}
