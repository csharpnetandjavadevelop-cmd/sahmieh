using AutoMapper;
using Google.Protobuf.WellKnownTypes;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetAllKarevanOmreh;
using SingelWindow.GrpcService.protos.ExternalApi;

namespace Sahmie.Infra.Sql.Query.Mapper
{
    public class SahmieOmrehApiMapQueryConfig : Profile
    {
        public SahmieOmrehApiMapQueryConfig()
        {
            CreateMap<GetGrpsGetAllKarevanByProvinceIdResponse, GetAllKarevanOmrehResponse>().ReverseMap();

            CreateMap<GetGrpsGetAllKarevanByProvinceIdModel, GetAllKarevanByProvinceIdModel>()
                .ForMember(des => des.Value, map => map.MapFrom(vm => vm.KargroupId))
                .ForMember(des => des.Label, map => map.MapFrom(vm => vm.KargroupName))
                .ReverseMap();

        }
    }
}
