using Maad.Infra.Data.Sql.Queries;
using Sahmie.Infra.Sql.Query.Common;
using Sahmie.Core.Contract.Users.Queries;
using Maad.Core.ApplicationServices.Queries;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrgans;
using Sahmie.Core.RequestResponse.Users.Queries.Users.GetUsers;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;
using Maad.Core.Domain.Toolkits.ValueObjects;

namespace Sahmie.Infra.Sql.Query.Users.Repositories;

public class UserQueryRepository : BaseQueryRepository<SahmieQueryDbContext>, IUserQueryRepository
{
    #region DI & Ctor
    public UserQueryRepository(SahmieQueryDbContext dbContext) : base(dbContext)
    {
    }

    #endregion

    public async Task<DataResult<List<GetUsersResponse>>> GetUsersAsync(GetUsersQuery query)
    {
        var list = from u in _dbContext.Users
                   join province in _dbContext.Provinces on u.ProvinceId equals province.Id into pr
                   from p in pr.DefaultIfEmpty() 
                   where //u.Deleted == false &&
                        (query.Id == null || u.Id == query.Id)
                     && (string.IsNullOrEmpty(query.Mobile) || u.MobileNo == query.Mobile)
                     && (string.IsNullOrEmpty(query.NationalCode) || u.NationalCode == query.NationalCode)
                   select new GetUsersResponse()
                   {
                       Id = u.Id,
                       FullName = FullName.FromString(u.FirstName, u.LastName),
                       ProvinceId = u.ProvinceId,
                       ManegmentPanelUserId = u.ManegmentPanelUserId,
                       MobileNo = Mobile.FromString(u.MobileNo),
                       NationalCode = NationalCode.FromString(u.NationalCode),
                       OrganId = u.OrganId
                   };

        var res = new DataResult<List<GetUsersResponse>>()
        {
            TotalCount = list.Count(),
            Data = list.Skip(query.PageSize * (query.PageNumber - 1)).Take(query.PageSize).ToList(),
        };
        return res;
    }


}