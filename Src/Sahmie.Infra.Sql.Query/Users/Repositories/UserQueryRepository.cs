using Maad.Infra.Data.Sql.Queries;
using Sahmie.Infra.Sql.Query.Common;
using Sahmie.Core.Contract.Users.Queries;
using Maad.Core.ApplicationServices.Queries;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrgans;
using Sahmie.Core.RequestResponse.Users.Queries.Users.GetUsers;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;
using Maad.Core.Domain.Toolkits.ValueObjects;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using Sahmie.Core.RequestResponse.Users.Queries.UsersInRoles.GetUsersInRoles;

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
                   join organ in _dbContext.Organs on u.OrganId equals organ.Id into org
                   from o in org.Where(o => !o.IsDeleted).DefaultIfEmpty()
                   where //!o.IsDeleted &&
                        (query.Id == null || u.Id == query.Id)
                     && (string.IsNullOrEmpty(query.Mobile) || u.MobileNo == query.Mobile)
                     && (string.IsNullOrEmpty(query.NationalCode) || u.NationalCode == query.NationalCode)
                   select new GetUsersResponse()
                   {
                       Id = u.Id,
                       FirstName = u.FirstName,
                       LastName = u.LastName,
                       ProvinceId = u.ProvinceId,
                       ProvinceTitle = p.Title,
                       ManegmentPanelUserId = u.ManegmentPanelUserId,
                       MobileNo = u.MobileNo,
                       NationalCode = u.NationalCode,
                       OrganId = u.OrganId,
                       OrganTitle = o.Title
                   };

        var res = new DataResult<List<GetUsersResponse>>()
        {
            TotalCount = list.Count(),
            Data = list.Skip(query.PageSize * (query.PageNumber - 1)).Take(query.PageSize).ToList(),
        };
        return res;
    }

    public async Task<List<GetUsersInRolesResponse>> GetUsersInRolesAsync(string nationalCode)
    {
        var list = (from u in _dbContext.Users
                    join uir in _dbContext.UsersInRoles on u.Id equals uir.UserId
                    join r in _dbContext.Roles on uir.RoleId equals r.Id
                    where !uir.IsDeleted &&
                      u.NationalCode == nationalCode
                    select new GetUsersInRolesResponse()
                    {
                        UserId = u.Id,
                        RoleId = uir.RoleId,
                        RoleTitle = r.Title
                    }).ToList();


        return list;
    }
}