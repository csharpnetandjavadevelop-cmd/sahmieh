using Sahmie.Core.Domain.Common.Enums.MaritalStatus;
using Sahmie.Core.Domain.Common.Enums.Sex;
using Sahmie.Core.Domain.Common.ValueObjects.Addresses;
using Sahmie.Core.Domain.Periods.Entities;

namespace Sahmie.Core.Domain.Exceptions.Parameters
{
    public record ExceptionCreateParameter(string NationalCode,
                                           DateTime BirthDate,
                                           string FirstName,
                                           string LastName,
                                           string FatherName,
                                           Sex Sex,
                                           long LetterNo,
                                           string Description,
                                           int TypeId,
                                           int Year);
}
