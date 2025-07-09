using Sahmie.Core.Domain.Organs.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.Domain.Organs.Parameters
{
    public record OrganUpdateParameter(string Title, string Description, TypesOrgan TypeOrgan, bool IsWebService, long ProvinceId);
     
}
