using Maad.Core.ApplicationServices.Commands;
using Sahmie.Core.Domain.Common.Enums.Sex;

namespace Sahmie.Core.RequestResponse.SahmiehCerts.Commands.SahmiehCerts.CreateSahmie
{
    public class CreateSahmieWithNoClaimsCommand : ICommand<long>
    {
        //public long PeriodId { get; set; }
        //public long SubPeriodId { get; set; }
        public long SarfaslId { get; set; }
        //public long OrganSarfalId { get; set; }
        public string NationalCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FatherName { get; set; }
        public long? SanadNumber { get; set; }
        public string Mobile { get; set; }
        public DateTime BirthDate { get; set; }
        public long CityBirthPlaceId { get; set; }
        public long CityDispatchId { get; set; }
        public string PostalCode { get; set; }
        //public string Iban { get; set; }
        //public string Address { get; set; } 
        public long? KargroupId { get; set; }
        public Sex Sex { get; set; }
        public long? SanadNumberFollower { get; set; }
        public string? NationalCodeFollower { get; set; }
    }

    public class CreateSahmieCommand : ICommand<long>
    {
        public long OrganId { get; set; }
        public long ProvinceId { get; set; }
        public long SarfaslId { get; set; }
        //public long OrganSarfalId { get; set; }
        public string NationalCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FatherName { get; set; }
        public long? SanadNumber { get; set; }
        public string Mobile { get; set; }
        public DateTime BirthDate { get; set; }
        public long CityBirthPlaceId { get; set; }
        public long CityDispatchId { get; set; }
        public string PostalCode { get; set; }
        //public string Iban { get; set; }
        //public string Address { get; set; } 
        public long? KargroupId { get; set; }
        public long? SanadNumberFollower { get; set; }
        public string? NationalCodeFollower { get; set; }
    }
}
