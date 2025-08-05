using Maad.Core.ApplicationServices.Commands;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Periods.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.Exceptions.Commands.Exceptions.CreateException
{
    public class CreateExceptionCommand : ICommand<long>
    {
        public string NationalCode { get; set; }
        public DateTime BirthDate { get; set; } 
        public long LetterNo { get; set; }
        public string Description { get; set; }
        public PeriodType Type { get; set; }
        public int Year { get; set; }
    }
}
