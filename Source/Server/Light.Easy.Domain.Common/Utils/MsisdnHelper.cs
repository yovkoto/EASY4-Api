namespace Light.Easy.Domain.Common.Utils
{
    using System;
    using System.Text.RegularExpressions;

    public class MsisdnHelper
    {
        public static string ToGermanMsisdn(string value)
        {
            if (value == null)
            {
                throw new ArgumentNullException("MSISDN should not be null");
            }
            else
            {
                Regex rgx = new Regex("[^0-9]", RegexOptions.None, TimeSpan.FromSeconds(10));
                value = rgx.Replace(value, string.Empty);

                value = value.Replace(" ", string.Empty).Replace("\t", string.Empty).Replace("\n", string.Empty).Replace("\t", string.Empty);

                int first = 0;

                for (int i = 0; i < value.Length; i++)
                {
                    if (value.Substring(i, 1) != "0")
                    {
                        first = i;
                        break;
                    }
                }

                value = value.Substring(first);

                if (value.Length >= 2 && value.Substring(0, 2) != "49")
                {
                    value = "49" + value;
                }

                return value;
            }
        }

        public static string ToGermanMobile(string value)
        {
            string number = MsisdnHelper.ToGermanMsisdn(value);

            return "0" + (number.Length > 2 ? number.Substring(2) : number);
        }
    }
}
