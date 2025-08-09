using Maad.Core.ApplicationServices.Commands;
using Sahmie.Core.Domain.Common.Enums.MaritalStatus; 
using SingelWindow.CompletionInfo.GrpcClientService.protos.CompletionInfoUmrah;
using System.Text.Json.Serialization;

namespace Sahmie.Core.RequestResponse.SahmiehCerts.Commands.SahmiehCerts.CreateSahmie
{

    public class CreateSahmieCommand : ICommand<long>
    {
        [JsonIgnore]
        public long OrganId { get; set; }
        [JsonIgnore]
        public long ProvinceId { get; set; }
        public long SarfaslId { get; set; }
        //public long OrganSarfalId { get; set; }
        public string NationalCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FatherName { get; set; }
        public long? SanadNumber { get; set; }
        public string MobileNumber { get; set; }
        public DateTime BirthDate { get; set; }
        public long CityBirthPlaceId { get; set; }
        public long CityDispatchId { get; set; }
        public string PostalCode { get; set; }
        public Sex Sex { get; set; }

        public string IdNumber { get; set; }

        public long? KargroupId { get; set; }
        public long? SanadNumberFollower { get; set; }
        public string? NationalCodeFollower { get; set; }
        public long JobId { get; set; }
        public long EducationId { get; set; }
        public MaritalStatus MaritalStatus { get; set; }
        public Religion Religion { get; set; }
    }
}
