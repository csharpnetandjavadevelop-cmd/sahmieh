using CompletionInfo.Core.Domain.Common.Translators;
using Maad.Core.Domain.Exceptions;
using Maad.Core.Domain.ValueObjects;

namespace CompletionInfo.Core.Domain.Common.ValueObjects.Phones
{
    public class Landline : BaseValueObject<Landline>
    {
        #region Constructors

        public const int MAX_LENGTH = 8;

        public Landline(string landline, string areaCode)
        {
            if (string.IsNullOrWhiteSpace(landline))
                throw new InvalidValueObjectStateException(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(Landline));

            if (landline.Length > MAX_LENGTH)
                throw new InvalidValueObjectStateException(TranslatorKeys.VALIDATION_ERROR_MAX_LENGTH, nameof(Landline), MAX_LENGTH.ToString());

            if (string.IsNullOrWhiteSpace(areaCode))
                throw new InvalidValueObjectStateException(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(AreaCode));

            if (IsValidDigit(landline))
                throw new InvalidValueObjectStateException(TranslatorKeys.VALIDATION_ERROR_MUST_HAVE_BE_NUMBER, nameof(LandLine));

            if (IsValidDigit(areaCode))
                throw new InvalidValueObjectStateException(TranslatorKeys.VALIDATION_ERROR_MUST_HAVE_BE_NUMBER, nameof(AreaCode));

            LandLine = landline;
            AreaCode = areaCode;
        }

        #endregion

        #region Properties

        public string LandLine { get; private set; }
        public string AreaCode { get; private set; }

        #endregion

        #region Methods

        public static bool IsLandline(string landline)
        {
            if (string.IsNullOrWhiteSpace(landline))
                return false;

            if (landline.Length > MAX_LENGTH)
                return false;

            if (!IsValidDigit(landline))
                return false;

            return true;
        }

        public static bool IsValidDigit(string Value) => string.Concat(Value.Where(r => !char.IsWhiteSpace(r))) != "" && Value.All(char.IsDigit);

        public override int ObjectGetHashCode() => LandLine.GetHashCode();

        public override bool ObjectIsEqual(Landline otherObject) => LandLine == otherObject.LandLine;

        protected IEnumerable<object> GetEqualityComponents()
        {
            yield return LandLine;
        }

        #endregion
    }
}
