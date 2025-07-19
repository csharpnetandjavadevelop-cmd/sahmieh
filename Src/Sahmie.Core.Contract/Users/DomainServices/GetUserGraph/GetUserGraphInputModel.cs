using Maad.Core.Domain.Toolkits.ValueObjects;
using Maad.Core.Domain.ValueObjects;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;

namespace Sahmie.Core.Contract.Users.DomainServices.GetUserGraph
{
    public class GetUserGraphInputModel
    {
        public long? Id { get; set; }
        public BusinessId? BusinessId { get; set; }
        public string NationalCode { get; set; }
        public string FisrtName { get; set; }
        public string LastName { get; set; }
        public string MobileNo { get; set; }
        public long ManegmentPanelUserId { get; set; }
        public long ProvinceId { get; set; }
        public long OrganId { get; set; }
    }
}
