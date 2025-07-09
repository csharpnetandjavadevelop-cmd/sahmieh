using Maad.Core.ApplicationServices.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.Periods.Commands.SubPeriods.UpdateSubPeriod
{
    public class UpdateSubPeriodCommand : ICommand
    {
        public long Id { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public long PeriodId { get; set; }
    }
}
