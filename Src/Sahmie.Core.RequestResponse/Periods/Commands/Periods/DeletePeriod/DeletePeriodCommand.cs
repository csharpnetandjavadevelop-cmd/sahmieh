using Maad.Core.ApplicationServices.Commands;

namespace Sahmie.Core.RequestResponse.Periods.Commands.Periods.DeletePeriod;

public class DeletePeriodCommand : ICommand
{ 
    public long Id { get; set; }
}
