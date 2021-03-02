namespace Light.Easy.Osf.BusinessLogic.Soap
{
    using System.ServiceModel.Channels;
    using System.Xml;

    public class LightCustomMessage : Message
    {
        private readonly Message message;

        public LightCustomMessage(Message message)
        {
            this.message = message;
        }

        public override MessageHeaders Headers
        {
            get { return this.message.Headers; }
        }

        public override MessageProperties Properties
        {
            get { return this.message.Properties; }
        }

        public override MessageVersion Version
        {
            get { return this.message.Version; }
        }

        protected override void OnWriteStartBody(XmlDictionaryWriter writer)
        {
            writer.WriteStartElement("Body", "http://www.w3.org/2003/05/soap-envelope");
        }

        protected override void OnWriteBodyContents(XmlDictionaryWriter writer)
        {
            this.message.WriteBodyContents(writer);
        }

        protected override void OnWriteStartHeaders(XmlDictionaryWriter writer)
        {
            writer.WriteStartElement("Header", "http://www.w3.org/2003/05/soap-envelope");
        }

        protected override void OnWriteStartEnvelope(XmlDictionaryWriter writer)
        {
            writer.WriteStartElement("soap", "Envelope", "http://www.w3.org/2003/05/soap-envelope");
            writer.WriteAttributeString("xmlns", "bas", null, "http://www.vodafone.de/ESB/Schema/Common/BaseTypes-ESB-001");
            writer.WriteAttributeString("xmlns", "oas", null, "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");
            writer.WriteAttributeString("xmlns", "om", null, "http://www.vodafone.de/ESB/Service/SBUS/OM/OM-001");
            writer.WriteAttributeString("xmlns", "epsm", null, "http://www.arcor.net/outputmgmt/EPSM-OutputMgmt-002");
            writer.WriteAttributeString("xmlns", "mas", null, "http://www.arcor.net/Globals/MasterData-002");
            writer.WriteAttributeString("xmlns", "epsm1", null, "http://www.arcor.net/EPSM-CommonTypes-Kontaktrufnummer-001");
            writer.WriteAttributeString("xmlns", "doc", null, "http://www.arcor.net/Globals/DocSpecific-002");
            writer.WriteAttributeString("xmlns", "dom", null, "http://www.arcor.net/Globals/DomTypes-002");
            writer.WriteAttributeString("xmlns", "om1", null, "http://www.vodafone.de/ESB/Service/SBUS/OM/om-customer-reaction");
            writer.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
            writer.WriteAttributeString("xmlns", "xsd", null, "http://www.w3.org/2001/XMLSchema");
            writer.WriteAttributeString("xmlns", "calb", null, "http://www.vodafone.de/ESB/Service/SBUS/CALLBACK/SendDocumentCallback-001");
            writer.WriteAttributeString("xmlns", "epsm2", null, "http://www.arcor.net/EPSM-BaseTypes-001");
        }
    }
}
