using Maad.Core.ApplicationServices.Commands;

namespace Sahmie.Core.RequestResponse.Periods.Commands.OrganSarfasl.DeleteOrganSarfasl;

public class DeleteOrganSarfaslCommand : ICommand<long>
{
    public long PeriodId { get; set; }
    public long Id { get; set; }
}
