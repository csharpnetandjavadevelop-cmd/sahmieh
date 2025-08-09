using Maad.Core.ApplicationServices.Queries;
using Maad.Core.Domain.Data;
using Sahmie.Core.RequestResponse.Exceptions.Queries.Exceptions.GetExceptionById;
using Sahmie.Core.RequestResponse.Exceptions.Queries.Exceptions.GetExceptionByLetterNo;
using Sahmie.Core.RequestResponse.Exceptions.Queries.Exceptions.GetExceptions;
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

namespace Sahmie.Core.Contract.Exceptions.Queries
{
    public interface IExceptionQueryRepository : IQueryRepository
    {
        Task<GetExceptionByIdResponse> GetExceptionByIdAsync(long id);
        Task<GetExceptionByLetterNoResponse> GetExceptionByLetterNoAsync(long letterNo);
        Task<DataResult<List<GetExceptionsResponse>>> GetExceptionsAsync(GetExceptionsQuery query); 
    }
}
