using Maad.Core.ApplicationServices.Commands;

namespace Sahmie.Core.RequestResponse.Periods.Commands.Sarfasl.DeleteSarfasl;

public class DeleteSarfaslCommand : ICommand
{
    public long SubPeriodId { get; set; }
    public long PeriodId { get; set; }
    public long Id { get; set; }
}
