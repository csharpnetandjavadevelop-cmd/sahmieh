using Maad.Core.Domain.ValueObjects;

namespace Sahmie.Core.Contract.Organs.DomainServices.GetOrganGraph
{
    public class GetOrganGraphInputModel
    {
        public long? Id { get; set; }
        public BusinessId? BusinessId { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
    }
}
