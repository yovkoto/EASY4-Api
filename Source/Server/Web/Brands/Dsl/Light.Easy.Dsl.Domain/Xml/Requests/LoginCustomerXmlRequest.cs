namespace Light.Easy.Dsl.Domain.Xml.Requests
{
    using System;
    using System.Xml;
    using System.Xml.Schema;
    using System.Xml.Serialization;

    public class LoginCustomerXmlRequest : Dtos.Requests.LoginCustomerRequestDto, IXmlSerializable
    {
        public XmlSchema GetSchema() => throw new NotImplementedException();

        public void ReadXml(XmlReader reader) => throw new NotImplementedException();

        public void WriteXml(XmlWriter writer)
        {
            // Write your custom XML element
            writer.WriteStartElement("requests");
            writer.WriteStartElement("syncFixedNetGetCustomerData");

            writer.WriteStartElement("orderId");
            writer.WriteValue(this.OrderId);
            writer.WriteEndElement();

            writer.WriteStartElement("requestType");
            writer.WriteValue("CustomerAndProductData");
            writer.WriteEndElement();

            writer.WriteStartElement("fixedNetPhoneNumber");

            writer.WriteStartElement("areaCode");
            writer.WriteValue(this.AreaCode);
            writer.WriteEndElement();

            writer.WriteStartElement("localNumber");
            writer.WriteValue(this.LocalNumber);
            writer.WriteEndElement();

            writer.WriteEndElement(); // fixedNetPhoneNumber

            writer.WriteStartElement("privateCustomerData");

            writer.WriteStartElement("birthDate");
            writer.WriteValue(this.BirthDate.ToString("yyyy-MM-dd"));
            writer.WriteEndElement(); // birthDate

            writer.WriteEndElement(); // privateCustomerData

            writer.WriteEndElement(); // syncFixedNetGetCustomerData
            writer.WriteEndElement(); // requests
        }
    }
}
