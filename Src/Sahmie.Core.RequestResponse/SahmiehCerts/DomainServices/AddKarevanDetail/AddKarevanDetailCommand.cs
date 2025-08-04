using Maad.Core.ApplicationServices.Commands;
using Maad.Core.Domain.Toolkits.ValueObjects;
using System.Text.Json.Serialization;
using Sahmie.Core.Domain.Common.ValueObjects.Addresses;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;
using Sahmie.Core.Domain.Organs.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.SahmiehCerts.DomainServices.AddKarevanDetail
{

    public class AddKarevanDetailCommand : ICommand
    {
        public string NationalCode { get; set; }
        public long InviteNo { get; set; }
        public string KarevanDetail { get; set; }
    }
}
