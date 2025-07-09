using Maad.Core.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph.Model
{
    public class IncludeOrganSarfaslModel
    {
        public long? Id { get; set; }
        public BusinessId? BusinessId { get; set; }
        public long? OrganId { get; set; }
        public long? ProvinceId { get; set; }
        public int? SahmiehCount { get; set; }
        public long? ManagerUserId { get; set; }
        public long? SarfaslId { get; set; }
        public bool? NeedAll { get; set; }
    }
}
