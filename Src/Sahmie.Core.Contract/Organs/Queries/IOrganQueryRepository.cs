using Maad.Core.ApplicationServices.Queries;
using Maad.Core.Domain.Data;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganById;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganByTitle;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrgans;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrgansDropDown;
using Sahmie.Core.RequestResponse.Organs.Queries.TypesOrgans.GetTypesOrgans;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.Contract.Organs.Queries
{
    public interface IOrganQueryRepository : IQueryRepository
    {
        Task<GetOrganByIdResponse> GetOrganByIdAsync(long id);
        Task<GetOrganByTitleResponse> GetOrganByTitleAsync(string title);
        Task<DataResult<List<GetOrgansResponse>>> GetOrgansAsync(GetOrgansQuery query);
        Task<List<GetOrgansDropDownResponse>> GetOrgansValueLabelAsync(GetOrgansDropDownQuery query);
        Task<List<GetTypesOrgansResponse>> GetTypesOrgansAsync(GetTypesOrgansQuery query);
    }
}
