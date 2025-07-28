using Maad.Core.ApplicationServices.Common;
using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Maad.Utilities.DateTimes;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Sahmie.Core.ApplicationServices.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.ApplicationServices.Users.DomainServices.SSO;
using Sahmie.Core.Contract.Users.Queries;
using Sahmie.Core.Domain.Common.Enums.DeathStatus;
using Sahmie.Core.Domain.Common.Enums.Sex;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.RequestResponse.Users.Queries.Users.GetSabteAhval;
using Sahmie.Core.RequestResponse.Users.Queries.Users.GetUser;
using Sahmie.Core.RequestResponse.Users.Queries.Users.GetUsers;
using Serilog;
using SingelWindow.ExternalApiGrpcClientService.ExternalApi.Interface;
using System.Text.Json;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using static Sahmie.Core.ApplicationServices.Users.DomainServices.SSO.SSO;

namespace Sahmie.Core.ApplicationServices.Users.Queries.Users.GetSabteAhval;

public class GetSabteAhvalHandler : QueryHandler<GetSabteAhvalQuery, GetSabteAhvalResponse>
{
    private static readonly ILogger _logger = Log.ForContext(typeof(GetSabteAhvalHandler));
    private readonly IServiceExternalRepository _serviceExternalRepository;
    private readonly IUserQueryRepository _queryRepository;
    private readonly IConfiguration _configuration;

    public GetSabteAhvalHandler(MaadServices maadServices,
                                IUserQueryRepository queryRepository,
                                IConfiguration configuration,
                                IServiceExternalRepository serviceExternalRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
        _configuration = configuration;
        _serviceExternalRepository = serviceExternalRepository;
    }

    public override async Task<QueryResult<GetSabteAhvalResponse>> Handle(GetSabteAhvalQuery request)
    {
        var sabtAhvalResponse = await _serviceExternalRepository.GetSabtAhaval(new()
        {
            BirthDate = request.BirthDate.ToPersianDateTimeString("yyyyMMdd"),
            NationalCode = request.NationalCode
        });

        _logger.Information("serviceExternalRepository GetSabtAhaval response : {@sabtAhvalResponse} ", sabtAhvalResponse);
        Sex genderSex = sabtAhvalResponse.Gender == "مرد" ? Sex.Man : Sex.Woman;
        DeathStatus deathStatusSabteAhval = sabtAhvalResponse.DeathStatus == "0" ? DeathStatus.Alive : DeathStatus.Death;

        GetSabteAhvalResponse res = new GetSabteAhvalResponse()
        {
            FirstName = sabtAhvalResponse.Name,
            LastName = sabtAhvalResponse.Family,
            FatherName = sabtAhvalResponse.FatherName,
            sex = sabtAhvalResponse.Gender,
            sexId = (byte)genderSex,
            DeathStatus = deathStatusSabteAhval.ToString(),
            NationalCode = request.NationalCode,
            IdNo = sabtAhvalResponse.ShenasnameNo,
            BirthDate = request.BirthDate,
            BirthDateShamsi = sabtAhvalResponse.BirthDate,
        };

        return Result(res);
    }
}
