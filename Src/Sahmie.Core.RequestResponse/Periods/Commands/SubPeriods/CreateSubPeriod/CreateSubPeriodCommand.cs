using Maad.Core.ApplicationServices.Commands;
using Maad.Core.Domain.Toolkits.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponce.Periods.Commands.SubPeriods.CreateSubPeriod
{
    public class CreateSubPeriodCommand : ICommand<long>
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public long PeriodId { get; set; }
    }
    
}
