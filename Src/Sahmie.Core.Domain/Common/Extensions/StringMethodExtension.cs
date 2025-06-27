using Maad.Utilities.Extentions;

namespace CompletionInfo.Core.Domain.Common.Extensions
{
    public static class StringMethodExtension
    {
        public static bool IsValidDigit(string Value) => string.Concat(Value.Where(r => !char.IsWhiteSpace(r))) != "" && Value.All(char.IsDigit);
        public static bool IsNationalCode(string nationalCode)
        {
            if (string.IsNullOrWhiteSpace(nationalCode) || !nationalCode.IsLengthBetween(8, 10))
            {

                return false;
            }

            nationalCode = nationalCode.PadLeft(10, '0');
            if (!nationalCode.IsNumeric())
            {
                return false;
            }

            if (!IsFormat1Validate(nationalCode))
            {
                return false;
            }

            if (!IsFormat2Validate(nationalCode))
            {
                return false;
            }

            return true;
            static bool IsFormat1Validate(string nationalCode)
            {
                string[] source = new string[10] { "0000000000", "1111111111", "2222222222", "3333333333", "4444444444", "5555555555", "6666666666", "7777777777", "8888888888", "9999999999" };
                if (!source.Contains(nationalCode))
                {
                    return true;
                }

                return false;
            }

            static bool IsFormat2Validate(string nationalCode)
            {
                char[] array = nationalCode.ToCharArray();
                int num = Convert.ToInt32(array[0].ToString()) * 10;
                int num2 = Convert.ToInt32(array[1].ToString()) * 9;
                int num3 = Convert.ToInt32(array[2].ToString()) * 8;
                int num4 = Convert.ToInt32(array[3].ToString()) * 7;
                int num5 = Convert.ToInt32(array[4].ToString()) * 6;
                int num6 = Convert.ToInt32(array[5].ToString()) * 5;
                int num7 = Convert.ToInt32(array[6].ToString()) * 4;
                int num8 = Convert.ToInt32(array[7].ToString()) * 3;
                int num9 = Convert.ToInt32(array[8].ToString()) * 2;
                int num10 = Convert.ToInt32(array[9].ToString());
                int num11 = num + num2 + num3 + num4 + num5 + num6 + num7 + num8 + num9;
                int num12 = num11 % 11;
                if (num12 < 2 && num10 == num12 || num12 >= 2 && 11 - num12 == num10)
                {
                    return true;
                }

                return false;
            }
        }
    }
}
