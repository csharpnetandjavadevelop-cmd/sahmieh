using CompletionInfo.Core.Domain.Common.Translators;
using Maad.Core.Domain.Exceptions;
using Maad.Core.Domain.ValueObjects;

namespace CompletionInfo.Core.Domain.Common.ValueObjects.Abbrivation
{
    public class Abbrevation : BaseValueObject<Abbrevation>
    {
        #region Constructors

        public const int MAX_LENGTH = 10;
        private Abbrevation() { }
        public Abbrevation(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidValueObjectStateException(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(Abbrevation));

            if (value.Length > MAX_LENGTH)
                throw new InvalidValueObjectStateException(TranslatorKeys.VALIDATION_ERROR_MAX_LENGTH, nameof(Abbrevation), MAX_LENGTH.ToString());

            Value = value;
        }

        #endregion

        #region Properties

        public string Value { get; private set; }

        #endregion

        #region Methods

        public override int ObjectGetHashCode() => Value.GetHashCode();

        public override bool ObjectIsEqual(Abbrevation otherObject) => Value == otherObject.Value;

        #endregion
    }
}
