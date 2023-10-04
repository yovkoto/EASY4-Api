namespace Light.Easy.Domain.Shared.Utils
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Text.RegularExpressions;

    public static class StringExtension
    {
        public static string TransformUmlautsToUnicodeHex(this string input)
        {
            string pattern = "[äöüÄÖÜß]";
            string transformedString = Regex.Replace(input, pattern,  match =>
            {
                return "\\u" + ((int)match.Value[0]).ToString("X4");
            });
            return transformedString;
        }
    }
}
