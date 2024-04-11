namespace Light.Easy.Domain.Common.Extensions
{
    using System.Collections.Generic;

    public static class CollectionExtensions
    {
        /// <summary>
        /// Creates a list of the given item.
        /// </summary>
        /// <typeparam name="T">Any type.</typeparam>
        /// <param name="item">The item.</param>
        /// <returns>List<typeparamref name="T"/>.</returns>
        public static IList<T> SingleToList<T>(this T item) => new List<T>() { item };
    }
}
