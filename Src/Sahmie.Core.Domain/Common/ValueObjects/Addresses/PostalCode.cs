using Maad.Core.Domain.Exceptions;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Maad.Core.Domain.ValueObjects;
using Sahmie.Core.Domain.Common.Extensions;
using Sahmie.Core.Domain.Common.Translators;

namespace Sahmie.Core.Domain.Common.ValueObjects.Addresses
{
    public class PostalCode : BaseValueObject<PostalCode>
    {
        #region Constructors

        public const int MAX_LENGTH = 10;

        public PostalCode(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidValueObjectStateException(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(PostalCode));

            if (value.Length != MAX_LENGTH)
                throw new InvalidValueObjectStateException(TranslatorKeys.VALIDATION_ERROR_MAX_LENGTH, nameof(PostalCode), MAX_LENGTH.ToString());

            if (!StringMethodExtension.IsValidDigit(value))
                throw new InvalidValueObjectStateException(TranslatorKeys.VALIDATION_ERROR_MUST_HAVE_BE_NUMBER, nameof(PostalCode));

            Value = value;
        }

        #endregion

        #region Properties

        public string Value { get; private set; }

        #endregion

        #region Methods

        public static PostalCode FromString(string value)
        {
            return new PostalCode(value);
        }

        public static bool IsPostalCode(string postalCode)
        {
            if (string.IsNullOrWhiteSpace(postalCode))
                return false;

            if (postalCode.Length != MAX_LENGTH)
                return false;

            if (!StringMethodExtension.IsValidDigit(postalCode))
                return false;

            return true;
        }

        public override int ObjectGetHashCode() => Value.GetHashCode();

        public override bool ObjectIsEqual(PostalCode otherObject) => Value == otherObject.Value;

        protected IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }

        #endregion
    }
}
