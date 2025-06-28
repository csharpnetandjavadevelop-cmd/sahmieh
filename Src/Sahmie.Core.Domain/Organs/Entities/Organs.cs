using CompletionInfo.Core.Domain.Common.DomainBusiness;
using CompletionInfo.Core.Domain.Common.Translators;
using Maad.Core.Domain.Entities;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Organs.Parameters;

namespace Sahmie.Core.Domain.Organs.Entities
{
    public class Organs : AggregateRoot
    {
        public Title Title { get; private set; }
        public Description Description { get; private set; }
        public TypesOrgan TypeOrgan { get; private set; }
        public bool IsWebService { get; private set; }

        private Organs(Title title, Description description, TypesOrgan typeOrgan, bool isWebService)
        {

            Title = title; 
            Description = description ;
            TypeOrgan= typeOrgan ;
            IsWebService = isWebService;
        }

        public static DomainBusinessResult<Organs> Create(OrganCreateParamter parameters)
        {
            DomainBusinessResult<Organs> result = new DomainBusinessResult<Organs>();

            if (string.IsNullOrWhiteSpace(parameters.Title))
            {
                result.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY,TranslatorKeys.OrganTitle);
                return result;
            }
            if (string.IsNullOrWhiteSpace(parameters.Description))
            {
                result.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.OrganDescription);
                return result;
            }
            result.Result = new Organs(Title.FromString(parameters.Title), Description.FromString(parameters.Description), parameters.TypeOrgan, parameters.IsWebService);
            return result ;
        }
    }
}
