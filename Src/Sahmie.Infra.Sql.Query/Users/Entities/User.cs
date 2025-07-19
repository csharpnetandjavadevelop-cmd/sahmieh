using Maad.Core.Domain.Toolkits.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Infra.Sql.Query.Users.Entities
{
    public class User
    {
        public long Id { get; set; }
        public Guid BusinessId { get; set; }
        public string NationalCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MobileNo { get; set; }
        public long ManegmentPanelUserId { get; set; }
        public long ProvinceId { get; set; }
        public long OrganId { get; set; }
        public string? CreatedByUserId { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string? ModifiedByUserId { get; set; }
        public DateTime? ModifiedDateTime { get; set; }
    }
}
