using Sahmie.Core.Domain.Common.Translators;
using System.ComponentModel;

namespace Sahmie.Core.Domain.Periods.Enums
{
    public enum PeriodType
    {
        [Description(TranslatorKeys.Haj)]
        Haj=1,
        [Description(TranslatorKeys.Umrah)]
        Umrah=2
    }
}
