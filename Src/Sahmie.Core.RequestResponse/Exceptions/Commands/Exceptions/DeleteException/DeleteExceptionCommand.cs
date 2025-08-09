using Maad.Core.ApplicationServices.Commands;

namespace Sahmie.Core.RequestResponse.Exceptions.Commands.Exceptions.DeleteException;

public class DeleteExceptionCommand : ICommand
{ 
    public long Id { get; set; }
}
