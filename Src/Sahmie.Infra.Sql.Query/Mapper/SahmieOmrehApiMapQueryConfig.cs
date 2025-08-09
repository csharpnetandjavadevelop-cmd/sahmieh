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


            CreateMap<GetGrpsGetAllKarevanByProvinceIdModel, GetAllKarevanValueLabel>()
                .ForMember(dest => dest.Value, opt => opt.MapFrom(vm => vm.KargroupId))
                .ForMember(dest => dest.Label, opt => opt.MapFrom(vm => vm.KargroupName)).ReverseMap();

            CreateMap<GetGrpsGetAllKarevanByProvinceIdResponse, List<GetAllKarevanValueLabel>>()
                .ConvertUsing((src, dest, context) =>
                context.Mapper.Map<List<GetAllKarevanValueLabel>>(src.Items));
        }
    }
}
