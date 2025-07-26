using Maad.Core.Domain.Entities;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Organs.Parameters;
using System.Reflection.Metadata;
using System.Security.Cryptography;

namespace Sahmie.Core.Domain.Organs.Entities
{
    public class Organ : AggregateRoot
    {
        public Title Title { get; private set; }
        public Description Description { get; private set; }
        public TypesOrgan TypeOrgan { get; private set; }
        public bool IsWebService { get; private set; }
        public long ProvinceId { get; private set; }
        public bool IsDeleted { get; private set; }
        public long TypeOrganId { get; private set; }

        private Organ() { }
        public Organ(OrganCreateParamter parameter)
        {

            Title = Title.FromString(parameter.Title);
            Description = Description.FromString(parameter.Description);
            TypeOrgan = parameter.TypesOrgan;
            IsWebService = parameter.IsWebService;
            IsDeleted = false;
        }

        public static DomainBusinessResult<Organ> Create(OrganCreateParamter parameters)
        {
            DomainBusinessResult<Organ> result = new DomainBusinessResult<Organ>();

            validate(parameters.Title, parameters.Description);
            //result.Result = new Organ(Title.FromString(parameters.Title), Description.FromString(parameters.Description), parameters.TypeOrgan, parameters.IsWebService);
            result.Result = new Organ(parameters);
            return result;
        }

        private static DomainBusinessResult<Organ> validate(string Title, string Description)
        {
            DomainBusinessResult<Organ> result = new DomainBusinessResult<Organ>();

            if (string.IsNullOrWhiteSpace(Title))
            {
                result.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.OrganTitle);
                return result;
            }
            if (string.IsNullOrWhiteSpace(Description))
            {
                result.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.OrganDescription);
                return result;
            }

            return result;
        }

        public void update(OrganUpdateParameter parameters)
        {
            validate(parameters.Title, parameters.Description);
            Title = parameters.Title;
            Description = parameters.Description;
            TypeOrgan = parameters.TypeOrgan;
            IsWebService = parameters.IsWebService;
        }

        public void Delete()
        {
            IsDeleted = true;
        }
    }
}
