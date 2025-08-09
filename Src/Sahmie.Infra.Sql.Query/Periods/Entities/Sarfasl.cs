

using Google.Protobuf.Reflection;
using Maad.Infra.Data.MaadAttribute;
using Sahmie.Core.Domain.Periods.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sahmie.Infra.Sql.Query.Periods.Entities
{
    //[LogicallyDeleted(retruninselect: false)]
    public class Sarfasl
    {
        public long Id { get; set; }
        public Guid BusinessId { get; set; }
        public long SubPeriodId { get; set; }
        public string Title { get; set; }
        public long OrganId { get; set; }
        public bool IsActive { get; set; }
        public int SahmiehCount { get; set; }
        public long ManagerUserId { get; set; }
        public TypeRegister TypeRegistry { get; set; }
        [NotMapped]
        public string TypeRegistryString
        {
            get
            {
                return TypeRegistry switch
                {
                    TypeRegister.WithSanad => "با سند",
                    TypeRegister.WithoutSanad => "بدون سند",
                    //TypeRegister.All => "همه",
                    _ => ""
                };
            }
            set { }
        }
        public int NotDispatchYears { get; set; }
        //public long? KargroupId { get; set; }
        public bool IsFollowParent { get; set; }
        public bool IsKarevanMandetory { get; set; }
        private readonly List<OrganSarfasl> _organSarfasls = new();
        public bool IsDeleted { get; set; }
        public string? CreatedByUserId { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string? ModifiedByUserId { get; set; }
        public DateTime? ModifiedDateTime { get; set; }
    }
}
