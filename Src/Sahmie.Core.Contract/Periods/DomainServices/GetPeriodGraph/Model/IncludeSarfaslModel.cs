using Maad.Core.Domain.Toolkits.ValueObjects;
using Maad.Core.Domain.ValueObjects;
using Sahmie.Core.Domain.Periods.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph.Model
{
    public class IncludeSarfaslModel
    {
        public long? Id { get; set; }
        public BusinessId? BusinessId { get; set; }
        public string? Title { get; set; } 
        public long? OrganId { get; set; }
        public bool? IsActive { get; set; }
        public int? SahmiehCount { get; set; }
        public long? ManagerUserId { get; set; }
        public int? TypeRegistry { get; set; }
        public int? NotDispatchYears { get; set; }
        public long? KargroupId { get; set; }
        public bool? NeedAll { get; set; }
        public IncludeOrganSarfaslModel? IncludeOrganSarfaslModel { get; set; }
    }
}
