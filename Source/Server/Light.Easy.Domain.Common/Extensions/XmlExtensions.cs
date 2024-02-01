namespace Light.Easy.Domain.Common.Extensions
{
    using System;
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

        public static string SerializeToXmlString<T>(this T dataToSerialize, Type explicitType = null)
        {
            try
            {
                var stringwriter = new System.IO.StringWriter();
                var serializer = new XmlSerializer(explicitType ?? typeof(T));
                serializer.Serialize(stringwriter, dataToSerialize);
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
                var stringReader = new System.IO.StringReader(xmlText);
                var serializer = new XmlSerializer(typeof(T));
                return (T)serializer.Deserialize(stringReader);
            }
            catch
            {
                throw;
            }
        }

        public static object DeserializeFromXmlString(this string xmlText, Type target)
        {
            try
            {
                var stringReader = new System.IO.StringReader(xmlText);
                var serializer = new XmlSerializer(target);
                return serializer.Deserialize(stringReader);
            }
            catch
            {
                throw;
            }
        }
    }
}
