using Maad.Core.Domain.Entities;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Organs.Parameters;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.Domain.Organs.Entities
{
    public class TypesOrgan:Entity
    {
        public Title Title { get; private set; }
        public Description Description { get; private set; } 

        private TypesOrgan() { }

        private TypesOrgan(Title title, Description description)
        {
            Title = title;
            Description = description ;
        }

        public static TypesOrgan Create(OraganTypesCreateParameter createParameter)
        {
            return new TypesOrgan(Title.FromString(createParameter.Title), Description.FromString(createParameter.Description));
        }

        public void Update(string newTitle, string newDescription)
        {
            Title = Title.FromString(newTitle);
            Description = Description.FromString(newDescription);
        }

    }
}
