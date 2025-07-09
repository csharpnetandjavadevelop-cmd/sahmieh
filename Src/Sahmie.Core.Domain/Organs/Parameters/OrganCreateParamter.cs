using Sahmie.Core.Domain.Organs.Entities;

namespace Sahmie.Core.Domain.Organs.Parameters
{
    public record OrganCreateParamter(string Title, string Description, TypesOrgan TypeOrgan, bool IsWebService, long ProvinceId);
}
