namespace Light.Easy.Web.Support.Domain.Extensions
{
    using System;
    using System.Globalization;
    using System.Runtime.CompilerServices;

    public static class KotlinSerializationExtensions
    {
        private const string CustomFormat = "yyyy-MM-dd'T'HH:mm:ss.fff";

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string ToDateTimeKotlinString(this DateTime? dateToFormat)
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

                if (DateTime.TryParseExact(strDateTme, CustomFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var kotlinDateTime))
                {
                    return kotlinDateTime;
                }
            }

            return null;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Guid? ToGuid(this int? value)
        {
            if (value.HasValue)
            {
                byte[] bytes = new byte[16];
                BitConverter.GetBytes(value.Value).CopyTo(bytes, 0);
                return new Guid(bytes);
            }

            return null;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Guid ToGuid(this string value)
        {
            if (string.IsNullOrWhiteSpace(value) || !Guid.TryParse(value, out var result))
            {
                return Guid.NewGuid();
            }

            return result;
        }
    }
}
