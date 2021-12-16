namespace Light.Easy.Epos.Domain.Xml.Extensions
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml.Linq;
    using System.Xml.XPath;

    public static class XDocumentExtensions
    {
        public static bool ElementExistsAny(this XDocument doc, string parrentElement, string element)
        {
            var elements = doc.XPathSelectElements($"//{parrentElement}//{element}");
            return elements != null && elements.Count() > 0;
        }

        public static string GetResponseIdFromDocument(this XDocument doc, string parrentElement)
        {
            string respId = doc.XPathSelectElement($"//*/*[@responseId]")?.Attribute("responseId").Value;
            if (respId == null)
            {
                respId = doc.XPathSelectElement($"//*/*[@ResponseId]")?.Attribute("ResponseId").Value;
            }

            return respId;
        }

        public static bool HasError(this XDocument doc)
        {
            bool hasError = doc.XPathSelectElement($"//*/Validierungsfehler") != null;
            if (!hasError)
            {
                hasError = doc.XPathSelectElement($"//*/error") != null;
            }

            return hasError;
        }

        public static string GetOrderIdFromDocument(this XDocument doc)
        {
            string orderId = doc.XPathSelectElement($"//*/orderId")?.Value;
            if (orderId == null)
            {
                orderId = doc.XPathSelectElement($"//*/AuftragsId")?.Value;
            }

            return orderId;
        }

        public static List<string> GetBase64DocsFromDocument(this XDocument doc)
        {
            List<string> base64 = new List<string>();

            var elements = doc.XPathSelectElements($"//*/Datei/Inhalt");

            return base64;
        }

        public static List<XDocument> ChunkDocument(this XDocument doc)
        {
            var newResponses = new List<XDocument>();

            var childs = doc.Root.Elements().ToArray(); // split into elements
            foreach (var child in childs)
            {
                var newDoc = new XDocument(new XElement(doc.Root.Name.LocalName, child));
                newResponses.Add(newDoc);
            }

            return newResponses;
        }
    }
}
