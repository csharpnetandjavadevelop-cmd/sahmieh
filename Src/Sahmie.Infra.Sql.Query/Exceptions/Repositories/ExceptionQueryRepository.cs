using Maad.Infra.Data.Sql.Queries;
using Sahmie.Infra.Sql.Query.Common;
using Sahmie.Core.Contract.Organs.Queries;
using Microsoft.EntityFrameworkCore;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrgans;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganByTitle;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganById;
using Maad.Core.ApplicationServices.Queries;
using Sahmie.Core.RequestResponse.Organs.Queries.TypesOrgans.GetTypesOrgans;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrgansDropDown;
using Sahmie.Core.Contract.Exceptions.Queries;
using Sahmie.Core.RequestResponse.Exceptions.Queries.Exceptions.GetExceptionByLetterNo;
using Sahmie.Core.RequestResponse.Exceptions.Queries.Exceptions.GetExceptions;
using Sahmie.Core.RequestResponse.Exceptions.Queries.Exceptions.GetExceptionById;

namespace Sahmie.Infra.Sql.Query.Exceptions.Repositories;

public class ExceptionQueryRepository : BaseQueryRepository<SahmieQueryDbContext>, IExceptionQueryRepository
{
    #region DI & Ctor
    public ExceptionQueryRepository(SahmieQueryDbContext dbContext) : base(dbContext)
    {
    }
    #endregion

    #region Organ


    #region GetOrganByTitle

    public async Task<GetExceptionByLetterNoResponse> GetExceptionByLetterNoAsync(long LetterNo)
    {
        var exception = await _dbContext.Exceptions
            .AsNoTracking()
            .Where(q => q.IsDeleted == false && q.LetterNo == LetterNo)
            .Select(q => new GetExceptionByLetterNoResponse()
            {
                Id = q.Id,
                NationalCode = q.NationalCode,
                BirthDate = q.BirthDate,
                FirstName = q.FirstName,
                LastName = q.LastName,
                Father = q.FatherName,
                SexId = (byte)q.Sex,
                Sex = q.SexString,
                LetterNo = q.LetterNo,
                Description = q.Description,
                TypeId = (byte)q.Type,
                Type = q.TypeString,
                Year = q.Year
            })
            .FirstOrDefaultAsync();

        return exception;
    }

    #endregion

    #region GetExceptionsAsync
    public async Task<DataResult<List<GetExceptionsResponse>>> GetExceptionsAsync(GetExceptionsQuery query)
    {
        var list = from q in _dbContext.Exceptions
                   where q.IsDeleted == false
                    && (query.PeriodType == null || q.Type == query.PeriodType)
                    && (query.Year == null || q.Year == query.Year)
                    && (query.NationalCode == null || q.NationalCode == query.NationalCode)
                   select new GetExceptionsResponse()
                   {
                       Id = q.Id,
                       NationalCode = q.NationalCode,
                       BirthDate = q.BirthDate,
                       FirstName = q.FirstName,
                       LastName = q.LastName,
                       Father = q.FatherName,
                       SexId = (byte)q.Sex,
                       Sex = q.SexString,
                       LetterNo = q.LetterNo,
                       Description = q.Description,
                       TypeId = (byte)q.Type,
                       Type = q.TypeString,
                       Year = q.Year
                   };

        var res = new DataResult<List<GetExceptionsResponse>>()
        {
            TotalCount = list.Count(),
            Data = list.Skip(query.PageSize * (query.PageNumber - 1)).Take(query.PageSize).ToList(),
        };
        return res;
    }
    #endregion

    #region GetExceptionByIdAsync
    public async Task<GetExceptionByIdResponse> GetExceptionByIdAsync(long id)
    {
        var Organ = from q in _dbContext.Exceptions
                    where q.IsDeleted == false && q.Id == id
                    select new GetExceptionByIdResponse
                    {
                        Id = q.Id,
                        NationalCode = q.NationalCode,
                        BirthDate = q.BirthDate,
                        FirstName = q.FirstName,
                        LastName = q.LastName,
                        Father = q.FatherName,
                        SexId = (byte)q.Sex,
                        Sex = q.SexString,
                        LetterNo = q.LetterNo,
                        Description = q.Description,
                        TypeId = (byte)q.Type,
                        Type = q.TypeString,
                        Year = q.Year
                    };


        return Organ.FirstOrDefault();
    }

    #endregion

    #endregion

}