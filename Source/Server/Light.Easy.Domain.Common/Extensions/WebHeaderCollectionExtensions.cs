namespace Light.Easy.Domain.Common.Extensions
{
    using System.Net;
    using System.Text;

    public static class WebHeaderCollectionExtensions
    {
        public static string GetHeadersString(this WebHeaderCollection headers)
        {
            if (headers.Count == 0)
            {
                return string.Empty;
            }

            var builder = new StringBuilder();

            for (int i = 0; i < headers.Count; i++)
            {
                string header = headers.GetKey(i);
                foreach (string value in headers.GetValues(i))
                {
                    builder.Append($"{header}={value}{Defaults.DefaultListSeparator}");
                }
            }

            return builder.ToString();
        }
    }
}
