using Maad.Core.Domain.Toolkits.ValueObjects; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Infra.Sql.Query.Roles.Entities
{
    public class Role
    {
        public long Id { get; set; }
        public Guid BusinessId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string? CreatedByUserId { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string? ModifiedByUserId { get; set; }
        public DateTime? ModifiedDateTime { get; set; }
    }
}
