namespace Light.Easy.Domain.Shared.Utils
{
    using System.IO;
    using System.Text;
    using System.Xml;
    using System.Xml.Serialization;

    public class Utf8StringWriter : StringWriter
    {
        public override Encoding Encoding => Encoding.UTF8;
    }

    public static class XmlSerializerExtensions
    {
        public static string Serialize<T>(this T Model, XmlSerializerNamespaces ns = null)
            where T : new()
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));

            using StringWriter textWriter = new Utf8StringWriter();
            using XmlWriter xmlWriter = new UnescapedXmlTextWriter(textWriter);

            if (ns != null)
                xmlSerializer.Serialize(xmlWriter, Model, ns);
            else
                xmlSerializer.Serialize(xmlWriter, Model);

            return Normalize(textWriter.ToString());
        }

        /*public static string Serialize<T>(this T Model, XmlSerializerNamespaces ns = null)
            where T : new()
        {
            XmlWriterSettings settings = new XmlWriterSettings();

            settings.Encoding = Encoding.UTF8;

            XmlSerializer xmlSerializer = new XmlSerializer(Model.GetType());

            StringWriter textWriter = new StringWriter();

            if (ns != null)
            {
                xmlSerializer.Serialize(textWriter, Model, ns);
            }
            else
            {
                xmlSerializer.Serialize(textWriter, Model);
            }

            return Normalize(textWriter.ToString());
        }*/

        private static string Normalize(this string Data)
        {
            return Data.Replace("utf-16", "utf-8");
        }

        public static T Deserialize<T>(this string Data)
            where T : new()
        {
            XmlSerializer xml = new XmlSerializer(typeof(T));

            MemoryStream memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(Normalize(Data)));

            XmlTextReader xmlTextReader = new XmlTextReader(memoryStream);

            T nt = new T();

            nt = (T)xml.Deserialize(xmlTextReader);

            return nt;
        }

        public static void RemoveAnnotations(XmlNode node)
        {
            for (int i = node.ChildNodes.Count - 1; i >= 0; i--)
            {
                XmlNode childNode = node.ChildNodes[i];

                if (childNode.NodeType == XmlNodeType.Comment)
                {
                    node.RemoveChild(childNode);
                }
                else if (childNode.HasChildNodes)
                {
                    RemoveAnnotations(childNode);
                }
            }
        }

        public static string RemoveXmlDeclaration(string xml)
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xml);

            if (doc.FirstChild is XmlDeclaration declaration)
            {
                doc.RemoveChild(declaration);
            }

            return doc.InnerXml;
        }
    }
}
