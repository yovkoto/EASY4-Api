namespace Light.Easy.Domain.Common.Extensions
{
    using System.IO;
    using System.Runtime.Serialization;
    using System.Runtime.Serialization.Formatters.Binary;
    using System.Text;

    public static class MemoryExtensions
    {
        public static byte[] SerializeToMem<T>(this T obj)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                IFormatter formatter = new BinaryFormatter();
                formatter.Serialize(stream, obj);
                return stream.ToArray();
            }
        }

        public static T DeserializeFromMem<T>(this byte[] bytes)
        {
            using (MemoryStream ms = new MemoryStream(bytes))
            {
                IFormatter br = new BinaryFormatter();
                return (T)br.Deserialize(ms);
            }
        }

        public static MemoryStream ToMemmoryStream(this string value) => new MemoryStream(Encoding.ASCII.GetBytes(value ?? string.Empty));
    }
}
