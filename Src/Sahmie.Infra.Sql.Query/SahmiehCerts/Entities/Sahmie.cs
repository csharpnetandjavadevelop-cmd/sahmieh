using Maad.Core.Domain.Toolkits.ValueObjects;
using Maad.Infra.Data.MaadAttribute;
using Sahmie.Core.Domain.Common.Enums.MaritalStatus;
using Sahmie.Core.Domain.Common.ValueObjects.Addresses;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Periods.Enums;
using SingelWindow.CompletionInfo.GrpcClientService.protos.CompletionInfoUmrah;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Infra.Sql.Query.SahmiehCerts.Entities
{
    [LogicallyDeleted(retruninselect: false)]
    public class Sahmie
    {
        public long Id { get; set; }
        public Guid BusinessId { get; set; }
        public long PeriodId { get; set; }
        public long SubPeriodId { get; set; }
        public long SarfaslId { get; set; }
        public long OrganSarfaslId { get; set; }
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
        public string Address { get; set; }
        //public bool IsRegisteredInKarevan { get; set; }
        public string KarevanDetail { get; set; }
        public long? KargroupId { get; set; }
        public long? SanadNumberFollower { get; set; }
        public string? NationalCodeFollower { get; set; }
        public string? CreatedByUserId { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string? ModifiedByUserId { get; set; }
        public DateTime? ModifiedDateTime { get; set; }
        public bool IsDeleted { get; set; }
        public long InviteNo { get; set; }
        public long JobId { get; set; }
        public long EducationId { get; set; }
        public byte MaritalStatus { get; set; }
        public Religion Religion { get; set; }
        [NotMapped]
        public string ReligionString
        {
            get
            {
                return Religion switch
                {
                    Religion.Shia => "شیعه",
                    Religion.Sunni => "سنی",
                    _ => ""
                };
            }
            set { }
        }

    }
}
