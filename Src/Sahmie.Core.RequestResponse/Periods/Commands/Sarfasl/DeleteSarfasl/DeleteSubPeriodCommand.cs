using Maad.Core.ApplicationServices.Commands;

namespace Sahmie.Core.RequestResponse.Periods.Commands.Sarfasl.DeleteSarfasl;

public class DeleteSubPeriodCommand : ICommand
{
    public long PeriodId { get; set; }
    public long Id { get; set; }
}
