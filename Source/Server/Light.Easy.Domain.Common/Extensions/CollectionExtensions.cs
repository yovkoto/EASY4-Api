namespace Light.Easy.Domain.Common.Extensions
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public static class CollectionExtensions
    {
        public static IList<T> SingleToList<T>(this T item) => new List<T>() { item };
    }
}
