using Maad.Core.Domain.ValueObjects;

namespace Sahmie.Core.Contract.Exceptions.DomainServices.GetExceptionGraph
{
    public class GetExceptionGraphInputModel
    {
        public long? Id { get; set; }
        public BusinessId? BusinessId { get; set; }
        public string? NationalCode { get; set; } 
    }
}
