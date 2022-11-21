using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace Light.Easy.Domain.Common.Extensions
{
    public static class StringExtensions
    {
        private static Random random = new Random();

        public static string RandomString(int length = 16)
        {
            const string chars = "abcdef0123456789";

            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public static string RandomNumericString(int length = 6)
        {
            const string chars = "0123456789";

            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public static bool IsNumeric(this object value)
        {
            if (value == null)
                return false;

            double d = 0;

            return double.TryParse(value.ToString(), out d);
        }

        public static string ToNummericString(this string value) {
            Regex rgx = new Regex("[^0-9]");
            return rgx.Replace(value, "");
        }

        public static bool IsDate(this object value)
        {
            if (value == null)
                return false;

            DateTime d = new DateTime();

            return DateTime.TryParse(value.ToString(), out d);
        }

        const string HTML_TAG_PATTERN = "<.*?>";

        public static string StripHTML(string inputString)
        {
            return Regex.Replace
              (inputString, HTML_TAG_PATTERN, string.Empty);
        }
    }
}
