namespace Light.Easy.Epos.Domain.Xml.Extensions
{
    using System.Xml.Linq;
    using System.Xml.XPath;

    public static class XDocumentExtensions
    {
        public static string GetOrderIdFromRequestDocument(this XDocument doc)
        {
            string orderId = doc.XPathSelectElement("//requests//orderId").Value;
            return orderId;
        }
    }
}
