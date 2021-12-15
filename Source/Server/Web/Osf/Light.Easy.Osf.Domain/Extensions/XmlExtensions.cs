namespace Light.Easy.Osf.Domain.Extensions
{
    using System.CodeDom.Compiler;
    using System.IO;
    using System.Xml;
    using System.Xml.Serialization;

    public static class XmlExtensions
    {
        public static XmlDocument SerializeToXmlDocument(this object input)
        {
            XmlSerializer ser = new XmlSerializer(input.GetType());

            XmlDocument xd = null;

            using (MemoryStream memStm = new MemoryStream())
            {
                ser.Serialize(memStm, input);

                memStm.Position = 0;

                XmlReaderSettings settings = new XmlReaderSettings();
                settings.IgnoreWhitespace = true;

                using (var xtr = XmlReader.Create(memStm, settings))
                {
                    xd = new XmlDocument();
                    xd.Load(xtr);
                }
            }

            return xd;
        }

        public static string SerializeToXmlString<T>(this T dataToSerialize, bool pretty = false)
        {
            try
            {
                TextWriter writer = null;
                var stringwriter = new StringWriter();
                if (!pretty)
                {
                    writer = new StringWriter();
                }
                else
                {
                    writer = new IndentedTextWriter(stringwriter, "  ");
                }

                var serializer = new XmlSerializer(typeof(T));
                serializer.Serialize(writer, dataToSerialize);
                return stringwriter.ToString();
            }
            catch
            {
                throw;
            }
        }

        public static T DeserializeFromXmlString<T>(this string xmlText)
        {
            try
            {
                var stringReader = new StringReader(xmlText);
                var serializer = new XmlSerializer(typeof(T));
                return (T)serializer.Deserialize(stringReader);
            }
            catch
            {
                throw;
            }
        }
    }
}
