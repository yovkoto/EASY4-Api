namespace Light.Easy.Domain.Common.Extensions
{
    using System.Collections.Generic;
    using System.Linq;

    public static class IEnumerableExtensions
    {
        public static bool IsNullOrEmpty<T>(this IEnumerable<T> items)
        {
            return !(items?.Any() ?? false);
        }
    }
}
