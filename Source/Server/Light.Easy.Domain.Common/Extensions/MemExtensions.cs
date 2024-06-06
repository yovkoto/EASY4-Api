namespace Light.Easy.Domain.Common.Extensions
{
    using System.IO;
    using System.Text;

    public static class MemoryExtensions
    {
        public static MemoryStream ToMemmoryStream(this string value) => new MemoryStream(Encoding.UTF8.GetBytes(value ?? string.Empty));
    }
}
