using Maad.Core.ApplicationServices.Commands;

namespace Sahmie.Core.RequestResponse.Periods.Commands.OrganSarfasl.DeleteOrganSarfasl;

public class DeleteOrganSarfaslCommand : ICommand
{
    //public long PeriodId { get; set; }
    //public long SubPeriodId { get; set; }
    public long SarfaslId { get; set; }
    public long Id { get; set; }
}
