using Maad.Core.ApplicationServices.Commands;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Periods.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.Periods.Commands.Sarfasl.CreateSarfasl
{
    public class CreateSarfaslCommand : ICommand<long>
    {
        public long PeriodId { get; set; }
        public long SubPeriodId { get; set; }
        public string Title { get; set; }
        public long OrganId { get; set; }
        public bool IsActive { get; set; }
        public int SahmiehCount { get; set; }
        public CreateSarfaslUser ManagerUser { get; set; }
        public int TypeRegistry { get; set; }
        public int NotDispatchYears { get; set; }
        //public long? KargroupId { get; set; }
        public bool IsFollowParent { get; set; }
        public bool IsKarevanMandetory { get; set; }
    }
    public class CreateSarfaslUser
    {
        public long Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NationalCode { get; set; }
        public string MobileNo { get; set; }
    } 
}
