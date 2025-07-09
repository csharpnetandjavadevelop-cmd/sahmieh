using Maad.Core.Domain.Toolkits.ValueObjects;
using Maad.Core.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph.Model
{
    public class IncludeSubPeriodsModel
    {
        public long? Id { get; set; }
        public BusinessId? BusinessId { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; } 
        public bool? NeedAll { get; set; }
        public IncludeSarfaslModel? IncludeSarfaslModel { get; set; }
    }
}
