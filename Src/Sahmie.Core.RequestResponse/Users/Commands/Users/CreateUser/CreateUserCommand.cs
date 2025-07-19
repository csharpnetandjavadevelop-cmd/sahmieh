using Maad.Core.ApplicationServices.Commands;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;
using Sahmie.Core.Domain.Organs.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.Users.Commands.Users.CreateUser
{
    public class CreateUserCommand : ICommand<long>
    {
        public NationalCode NationalCode { get; set; }
        public FullName FullName { get; set; }
        public Mobile MobileNo { get; set; }
        public long ManegmentPanelUserId { get; set; }
        public long ProvinceId { get; set; }
        public long OrganId { get; set; }
    }
}
