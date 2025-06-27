using CompletionInfo.Core.Domain.Common.Translators;
using Maad.Core.Domain.Exceptions;
using Maad.Core.Domain.ValueObjects;

namespace CompletionInfo.Core.Domain.Common.ValueObjects.PersonNames
{
    public class FullName : BaseValueObject<FullName>
    {
        #region Constructors

        public const int MIN_LENGTH = 2;
        public const int MAX_LENGTH = 100;

        public FullName(string firstName, string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new InvalidValueObjectStateException(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(FirstName));

            if (firstName.Length > MAX_LENGTH || firstName.Length < MIN_LENGTH)
                throw new InvalidValueObjectStateException(TranslatorKeys.VALIDATION_ERROR_STRING_LENGTH_BETWEEN, nameof(FirstName), MIN_LENGTH.ToString(), MAX_LENGTH.ToString());

            if (string.IsNullOrWhiteSpace(lastName))
                throw new InvalidValueObjectStateException(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(LastName));

            if (lastName.Length > MAX_LENGTH || lastName.Length < MIN_LENGTH)
                throw new InvalidValueObjectStateException(TranslatorKeys.VALIDATION_ERROR_STRING_LENGTH_BETWEEN, nameof(LastName), MIN_LENGTH.ToString(), MAX_LENGTH.ToString());

            FirstName = firstName;
            LastName = lastName;
        }

        #endregion

        #region Properties

        public string FirstName { get; private set; }
        public string LastName { get; private set; }

        #endregion

        #region Methods

        public static FullName FromString(string firstName, string lastName) => new FullName(firstName, lastName);

        public override int ObjectGetHashCode() => FirstName.GetHashCode() * LastName.GetHashCode();

        public override bool ObjectIsEqual(FullName otherObject) => FirstName == otherObject.FirstName && LastName == otherObject.LastName;

        #endregion

    }
}