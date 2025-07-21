using Maad.Core.ApplicationServices.Commands;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Periods.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.Periods.Commands.OrganSarfasl.CreateOrganSarfasl
{
    public class CreateOrganSarfaslCommand : ICommand<long>
    {
        //public long PeriodId { get; set; }
        //public long SubPeriodId { get; set; }
        public long SarfaslId { get; set; }
        //public long OrganId { get; set; }
        public long ProvinceId { get; set; }
        public int SahmiehCount { get; set; }
        public CreateOrganSarfaslUser ManagerUser { get; set; }
    }

    public class CreateOrganSarfaslUser
    {
        public long Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NationalCode { get; set; }
        public string MobileNo { get; set; }
    }

}
