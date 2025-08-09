using Sahmie.Core.Domain.Common.Enums.MaritalStatus;
using Sahmie.Core.Domain.Common.ValueObjects.Addresses;
using Sahmie.Core.Domain.Periods.Entities;

namespace Sahmie.Core.Domain.Exceptions.Parameters
{
    public record ExceptionUpdateParameter(long LetterNo,
                                           string Descrption);
}
