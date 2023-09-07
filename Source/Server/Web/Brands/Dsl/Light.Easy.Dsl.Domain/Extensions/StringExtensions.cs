namespace Light.Easy.Dsl.Domain.Extensions
{
    using System.Text.RegularExpressions;

    public static class StringExtensions
    {
        public static string StripHTML(this string htmlString, int maxLength = int.MaxValue, bool newLineBlanks = false)
        {
            if (string.IsNullOrEmpty(htmlString))
            {
                return htmlString;
            }

            if (newLineBlanks)
            {
                htmlString = htmlString.Replace("<br/>", " ").Replace("<BR/>", " ");
            }

            string pattern = @"<(.|\n)*?>";

            string s = Regex.Replace(htmlString, pattern, string.Empty);

            if (s.Length >= maxLength)
            {
                s = s.Substring(0, maxLength - 1);
            }

            return s;
        }
    }
}
