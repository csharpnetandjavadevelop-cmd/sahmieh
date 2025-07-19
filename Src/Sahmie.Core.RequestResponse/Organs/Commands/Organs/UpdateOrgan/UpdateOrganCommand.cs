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
        public string Title { get; set; }
        public string Description { get; set; }
        public long TypeOrganId { get; set; }
        public bool IsWebService { get; set; }
    }
}
