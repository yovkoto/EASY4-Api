namespace Light.Easy.Domain.Shared.Utils
{
    using System.Text.RegularExpressions;

    public static class StringExtension
    {
        public static string TransformUmlautsToUnicodeHex(this string input)
        {
            string pattern = "[äöüÄÖÜß]";
            string transformedString = Regex.Replace(input, pattern, match =>
           {
               return "\\u" + ((int)match.Value[0]).ToString("X4");
           });
            return transformedString;
        }

        public static string ReplaceUmlauts(this string input)
        {
            return input
                .Replace("Ä", "&#196;")
                .Replace("Ö", "&#214;")
                .Replace("Ü", "&#220;")
                .Replace("ä", "&#228;")
                .Replace("ö", "&#246;")
                .Replace("ü", "&#252;");
        }

        public static string ReplaceUmlautsForXml(this string input)
        {
            return input
                .Replace("Ä", "&#x00C4;") // U+00C4 is the Unicode for 'Ä'
                .Replace("Ö", "&#x00D6;") // U+00D6 for 'Ö'
                .Replace("Ü", "&#x00DC;") // U+00DC for 'Ü'
                .Replace("ä", "&#x00E4;") // U+00E4 for 'ä'
                .Replace("ö", "&#x00F6;") // U+00F6 for 'ö'
                .Replace("ü", "&#x00FC;"); // U+00FC for 'ü'
        }

        public static bool CustomConvert(this string value)
        {
            switch (value.Trim().ToUpper())
            {
                case "TRUE":
                case "YES":
                case "1":
                case "-1":
                    return true;
                default:
                    return false;
            }
        }

        public static string TransformForwardSlashes(this string value)
        {
            return value?.Replace('/', '\u2215');
        }
    }
}
