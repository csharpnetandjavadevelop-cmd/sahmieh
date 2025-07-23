using Maad.Core.ApplicationServices.Commands;

namespace Sahmie.Core.RequestResponse.Organs.Commands.Organs.DeleteOrgan;

public class DeleteOrganCommand : ICommand
{ 
    public long Id { get; set; }
}
