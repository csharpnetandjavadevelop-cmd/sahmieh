using AutoMapper;
using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.Contract.SahmiehCerts.Queries;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.SahmiehCerts.Entities;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganById;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslById;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetAllKarevanOmreh;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmieById;
using SingelWindow.ExternalApiGrpcClientService.ExternalApi.RegisterOmreh.Interface;

namespace Sahmie.Core.ApplicationServices.SahmiehCerts.Queries.SahmiehCerts.GetAllKarevanOmreh;

public class GetAllKarevanOmrehHandler : QueryHandler<GetAllKarevanOmrehQuery, List<GetAllKarevanValueLabel>>
{
    readonly IRegisterOmrehRepository _registerOmrehRepository;
    private readonly ISahmieQueryRepository _queryRepository;
    private readonly ITranslator _translator;
    private readonly IMapper _mapper;

    public GetAllKarevanOmrehHandler(MaadServices maadServices,
                                ISahmieQueryRepository queryRepository,
                                ITranslator translator,
                                IRegisterOmrehRepository registerOmrehRepository,
                                IMapper mapper)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
        _translator = translator;
        _registerOmrehRepository = registerOmrehRepository;
        _mapper = mapper;
    }

    public override async Task<QueryResult<List<GetAllKarevanValueLabel>>> Handle(GetAllKarevanOmrehQuery request)
    {
        QueryResult<GetAllKarevanOmrehResponse> result = new QueryResult<GetAllKarevanOmrehResponse>();
        var res = await _registerOmrehRepository.GetAllKarevanByProvinceIdAsync(new SingelWindow.GrpcService.protos.ExternalApi.GetGrpsGetAllKarevanByProvinceIdRequest() { ProvinceId = request.ProvinceId });
         
        return Result(_mapper.Map<List<GetAllKarevanValueLabel>>(res));
        //return Result(_mapper.Map<GetAllKarevanOmrehResponse>(res));
    }
}
