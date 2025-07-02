using Maad.Core.ApplicationServices.Commands;

namespace Sahmie.Core.RequestResponce.Periods.Commands.SubPeriods.DeleteSubPeriod;

public class DeleteSubPeriodCommand : ICommand
{
    public long PeriodId { get; set; }
    public long Id { get; set; }
}
