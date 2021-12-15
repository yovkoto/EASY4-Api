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
            var el = doc.XPathSelectElement($"//{parrentElement}//orderId").Attribute("responseId");
            if (el != null && !string.IsNullOrEmpty(el.Value))
            {
                return el.Value;
            }

            return null;
        }

        public static string GetOrderIdFromDocument(this XDocument doc, string parrentElement)
        {
            var el = doc.XPathSelectElement($"//{parrentElement}//orderId");
            if (el != null && !string.IsNullOrEmpty(el.Value))
            {
                return el.Value;
            }
            else
            {
                el = doc.XPathSelectElement($"//{parrentElement}//AuftragsId");
                if (el != null && !string.IsNullOrEmpty(el.Value))
                {
                    return el.Value;
                }
            }

            return null;
        }

        public static List<XDocument> ChunkDocument(this XDocument doc, int chunkSize, string rootElement)
        {
            var newResponses = new List<XDocument>();
            var responses = doc.Root.Elements();

            do
            {
                XDocument newResp = new XDocument(new XElement(rootElement));
                var chunk = responses.Take(chunkSize);
                newResp.Root.Add(chunk);
                chunk.Remove();
                newResponses.Add(newResp);
            } while (responses.Any());

            return newResponses;
        }
    }
}
