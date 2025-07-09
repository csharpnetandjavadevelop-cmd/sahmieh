using Maad.Core.ApplicationServices.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.Periods.Commands.OrganSarfasl.UpdateOrganSarfasl
{
    public class UpdateOrganSarfaslCommand : ICommand
    {
        public long Id { get; set; }
        public long PeriodId { get; set; }
        public long SubPeriodId { get; set; }
        public long SarfaslId { get; set; }
        public long OrganId { get; set; }
        public long ProvinceId { get; set; }
        public int SahmiehCount { get; set; }
        public long ManagerUserId { get; set; }
    }
}
