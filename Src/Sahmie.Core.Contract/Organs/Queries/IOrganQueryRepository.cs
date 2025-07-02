using Maad.Core.Domain.Data;
using Sahmie.Core.RequestResponce.Organs.Queries.Organs.GetOrganByTitle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.Contract.Organs.Queries
{
    public interface IOrganQueryRepository : IQueryRepository
    {
        Task<GetOrganByTitleResponse> GetOrganByTitleAsync(string title);
    }
}
