using Maad.Core.Domain.Exceptions;
using Maad.Core.Domain.ValueObjects;
using Sahmie.Core.Domain.Common.Extensions;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Common.ValueObjects.Addresses;

namespace Sahmie.Core.Domain.Common.ValueObjects.Phones
{
    public class Mobile : BaseValueObject<Mobile>
    {
        #region Constructors

        public const int MAX_LENGTH = 11;

        public Mobile(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidValueObjectStateException(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(Mobile));

            if (value.Length != MAX_LENGTH)
                throw new InvalidValueObjectStateException(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(Mobile));

            if (!value.StartsWith("09"))
                throw new InvalidValueObjectStateException(TranslatorKeys.VALIDATION_ERROR_FORMAT_INCORRECT, nameof(Mobile));

            if (!StringMethodExtension.IsValidDigit(value))
                throw new InvalidValueObjectStateException(TranslatorKeys.VALIDATION_ERROR_MUST_HAVE_BE_NUMBER, nameof(Mobile));

            Value = value;
        }

        #endregion

        #region Properties

        public string Value { get; private set; }

        #endregion

        #region Methods

        public static Mobile FromString(string value)
        {
            return new Mobile(value);
        }
        public static bool IsMobileNumber(string mobileNumber)
        {
            if (string.IsNullOrWhiteSpace(mobileNumber))
                return false;

            if (mobileNumber.Length != MAX_LENGTH)
                return false;

            if (!mobileNumber.StartsWith("09"))
                return false;

            if (!StringMethodExtension.IsValidDigit(mobileNumber))
                return false;

            return true;
        }

        public bool Equals2(object obj)
        {
            return obj is Mobile other && Value == other.Value;
        }

        public override int ObjectGetHashCode() => Value.GetHashCode();

        public override bool ObjectIsEqual(Mobile otherObject) => Value == otherObject.Value;

        protected IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }

        #endregion
    }
}