using Maad.Core.Domain.Toolkits.ValueObjects;
using Maad.Infra.Data.MaadAttribute;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Periods.Entities;
using Sahmie.Core.Domain.Periods.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Infra.Sql.Query.Periods.Entities
{
    //[LogicallyDeleted(retruninselect: false)]
    public class OrganSarfasl
    {
        public long Id { get; set; }
        public Guid BusinessId { get; set; }
        public long OrganId { get; set; }
        public long ProvinceId { get; set; }
        public int SahmiehCount { get; set; }
        public long ManagerUserId { get; set; }
        public long SarfaslId { get; set; } 
        public bool IsDeleted { get; set; }
        public string? CreatedByUserId { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string? ModifiedByUserId { get; set; }
        public DateTime? ModifiedDateTime { get; set; }
    }
}
