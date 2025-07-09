using Maad.Core.ApplicationServices.Commands;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Organs.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.Organs.Commands.Organs.UpdateOrgan
{
    public class UpdateOrganCommand : ICommand
    {
        public long Id { get; set; }
        public Title Title { get; set; }
        public Description Description { get; set; }
        public TypesOrgan TypeOrgan { get; set; }
        public bool IsWebService { get; set; }
        public long ProvinceId { get; set; }
    }
}
