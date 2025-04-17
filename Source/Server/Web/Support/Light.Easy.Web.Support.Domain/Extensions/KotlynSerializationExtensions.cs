namespace Light.Easy.Web.Support.Domain.Extensions
{
    using System;
    using System.Globalization;
    using System.Runtime.CompilerServices;

    public static class KotlynSerializationExtensions
    {
        private const string CustomFormat = "yyyy-MM-dd'T'HH:mm:ss.fff";

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string ToDateTimeString(this DateTime? dateToFormat)
        {
            var formattedDate = dateToFormat.HasValue
                ? dateToFormat.Value.ToString(CustomFormat, CultureInfo.InvariantCulture)
                : null;

            return formattedDate;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTime? ToDateTime(this string strDateTme)
        {
            if (!string.IsNullOrWhiteSpace(strDateTme))
            {
                if (DateTime.TryParse(strDateTme, out var normalDateTime))
                {
                    return normalDateTime;
                }

                if (DateTime.TryParseExact(strDateTme, CustomFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var kotlynDateTime))
                {
                    return kotlynDateTime;
                }
            }

            return null;
        }
    }
}
