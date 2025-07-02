using Maad.Core.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph.Model
{
    public class IncludeControllersModel
    {
        public long? Id { get; set; }
        public BusinessId? BusinessId { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public bool? NeedAll { get; set; }
        public IncludeSubPeriodsModel? IncludeActionsModel { get; set; }
    }
}
