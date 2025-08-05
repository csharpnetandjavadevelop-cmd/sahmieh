using Maad.Core.ApplicationServices.Commands;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Organs.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.Exceptions.Commands.Exceptions.UpdateException
{
    public class UpdateExceptionCommand : ICommand
    {
        public long Id { get; set; }
        public long LetterNo { get; set; }
        public string Description { get; set; } 
    }
}
