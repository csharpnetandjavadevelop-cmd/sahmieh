using Maad.Core.Domain.Entities;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Organs.Parameters;

namespace Sahmie.Core.Domain.Organs.Entities
{
    public class Organs : AggregateRoot
    {
        public Title Title { get; private set; }
        public Title Description { get; private set; }
        public bool IsWebService { get; private set; }

        private Organs(Title title, Title description, bool isWebService)
        {
            Title = title;
            Description = description;
            IsWebService = isWebService;
        }

        public static Organs Create(OrganCreateParamter parameters)
        {
            if (string.IsNullOrWhiteSpace(parameters.Title))
                throw new DomainException("نام ارگان الزامی است");
            var titleVo = new Title(parameters.Title);
            var descVo = new Title(parameters.Description);
            return new Organs(titleVo, descVo, parameters.IsWebService);
        }
    }
}
