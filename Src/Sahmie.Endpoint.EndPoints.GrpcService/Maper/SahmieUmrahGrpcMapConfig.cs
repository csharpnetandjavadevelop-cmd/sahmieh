using AutoMapper;
using Google.Protobuf.WellKnownTypes;
using Sahmie.Core.RequestResponse.SahmiehCerts.DomainServices.GetSahmiesByNationalCode;
using Sahmie.Core.RequestResponse.SahmiehCerts.DomainServices.IsNotRegisteredInKarevan;
using Sahmie.Core.RequestResponse.SahmiehCerts.DomainServices.IsRegisteredInKarevan;
using Sahmie.Endpoint.EndPoints.GrpcService.Protos;


namespace Sahmie.Endpoint.EndPoints.GrpcService.Maper;

public class SahmieUmrahGrpcMapConfig : Profile
{
    public SahmieUmrahGrpcMapConfig()
    {
        CreateMap<DateTime, Timestamp>()
            .ConvertUsing(dt => Timestamp.FromDateTime(DateTime.SpecifyKind(dt, DateTimeKind.Utc)));

        CreateMap<Timestamp, DateTime>()
            .ConvertUsing(ts => ts.ToDateTime());


        CreateMap<GetSahmieByNationalCodeQuery, GetSahmieByNationalCodeGrpcRequest>().ReverseMap();

        CreateMap<GetSahmieByNationalCodeResponce, GetSahmieByNationalCodeGrpcResponse>()
                      .ForAllMembers(opt =>
                      {
                          opt.AllowNull();
                          opt.Condition((src, dest, srcMember) => srcMember != null);
                      });

        CreateMap<GetSahmieByNationalCodeGrpcResponse, GetSahmieByNationalCodeResponce>()
                   .ForAllMembers(opt =>
                   {
                       opt.AllowNull();
                       opt.Condition((src, dest, srcMember) => srcMember != null);
                   });

        CreateMap<UpdateIsRegisteredInKarevanGrpcRequest, IsRegisteredInKarevanCommand>().ReverseMap();
        CreateMap<UpdateIsNotRegisteredInKarevanGrpcRequest, IsNotRegisteredInKarevanCommand>().ReverseMap();
    }
}