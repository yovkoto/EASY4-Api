namespace Light.Easy.Domain.Common.Utils
{
    using System.IO;
    using System.Text;
    using System.Xml;
    using System.Xml.Serialization;

    public static class XmlHelper
    {
        public static string Serialize<T>(this T model, XmlSerializerNamespaces ns = null)
            where T : new()
        {
            XmlWriterSettings settings = new XmlWriterSettings();

            settings.Encoding = Encoding.UTF8;

            XmlSerializer xmlSerializer = new XmlSerializer(model.GetType());

            StringWriter textWriter = new StringWriter();

            if (ns != null)
            {
                xmlSerializer.Serialize(textWriter, model, ns);
            }
            else
            {
                xmlSerializer.Serialize(textWriter, model);
            }

            return Normalize(textWriter.ToString());
        }

        public static T Deserialize<T>(this string data)
            where T : new()
        {
            XmlSerializer xml = new XmlSerializer(typeof(T));

            MemoryStream memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(Normalize(data)));

            XmlTextReader xmlTextReader = new XmlTextReader(memoryStream);

            T nt = new T();

            nt = (T)xml.Deserialize(xmlTextReader);

            return nt;
        }

        private static string Normalize(this string data)
        {
            return data.Replace("utf-16", "utf-8");
        }
    }
}
