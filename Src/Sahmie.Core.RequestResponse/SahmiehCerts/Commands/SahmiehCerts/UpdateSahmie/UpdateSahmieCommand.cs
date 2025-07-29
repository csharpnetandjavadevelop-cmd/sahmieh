using Maad.Core.ApplicationServices.Commands;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.ValueObjects.Addresses;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;
using Sahmie.Core.Domain.Organs.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.SahmiehCerts.Commands.SahmiehCerts.UpdateSahmie
{
    public class UpdateSahmieWithNoClaimsCommand : ICommand
    {
        public long Id { get; set; }
        //public long PeriodId { get; set; }
        //public long SubPeriodId { get; set; }
        public long SarfaslId { get; set; }
        //public long OrganSarfalId { get; set; }
        //public string NationalCode { get; set; }
        //public string FirstName { get; set; }
        //public string LastName { get; set; }
        //public string FatherName { get; set; }
        //public long? SanadNumber { get; set; }
        //public string Mobile { get; set; }
        //public DateTime BirthDate { get; set; }
        public long CityBirthPlaceId { get; set; }
        public long CityDispatchId { get; set; }
        public string PostalCode { get; set; }
        //public string Iban { get; set; }
        //public string Address { get; set; }
        //public bool IsRegisteredInKarevan { get; set; }
        public long? KargroupId { get; set; }

    }

    public class UpdateSahmieCommand : ICommand
    {
        public long Id { get; set; }
        public long OrganId { get; set; }
        public long ProvinceId { get; set; }
        public long SarfaslId { get; set; }
        //public long OrganSarfalId { get; set; }
        //public string NationalCode { get; set; }
        //public string FirstName { get; set; }
        //public string LastName { get; set; }
        //public string FatherName { get; set; }
        //public long? SanadNumber { get; set; }
        //public string Mobile { get; set; }
        //public DateTime BirthDate { get; set; }
        public long CityBirthPlaceId { get; set; }
        public long CityDispatchId { get; set; }
        public string PostalCode { get; set; }
        //public string Iban { get; set; }
        //public string Address { get; set; }
        //public bool IsRegisteredInKarevan { get; set; }
        public long? KargroupId { get; set; }

    }
}
