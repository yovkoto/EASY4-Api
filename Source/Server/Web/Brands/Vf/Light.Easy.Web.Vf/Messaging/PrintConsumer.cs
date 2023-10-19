namespace Light.Easy.Web.Vf.Messaging
{
    using System.Collections.Generic;
    using System.IO;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml;
    using System.Xml.Serialization;
    using GreenPipes;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Brand;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Vf.Domain.Xml.Print;
    using Light.Easy.Web.Vf.Domain.Xml.SyncRetrieveGroupInformation;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using static Light.Easy.Domain.Common.Constants;

    public class GetPrintConsumerDefinition : MassTransit.Definition.ConsumerDefinition<PrintConsumer>
    {
        private const int RetryCount = 3;
        private const int RetryInterval = 3_000;

        public GetPrintConsumerDefinition()
        {
            this.EndpointName = "booking-print-vf";
        }

        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<PrintConsumer> consumerConfigurator)
        {
            endpointConfigurator.UseMessageRetry(r => r.Interval(RetryCount, RetryInterval));

            base.ConfigureConsumer(endpointConfigurator, consumerConfigurator);
        }
    }

    public class PrintConsumer : IConsumer<OperationContextTyped<OrderInitiateDTO>>
    {
        private static readonly string EposUrl = ContainerContext.Current.GetContainer(Containers.Epos).Url;
        private readonly ICache cache;
        private readonly EasyPrincipal principal;

        public PrintConsumer(ICache cache)
        {
            this.cache = cache;
            this.principal = new EasyPrincipal();
        }

        public async Task Consume(ConsumeContext<OperationContextTyped<OrderInitiateDTO>> context)
        {
            string token = context.Message.Headers.TryGetValue("token", out var tokenValue)
                            ? tokenValue as string
                            : null;

            Dictionary<string, string> decodedClaims = this.principal.DecodeJwtToken(token);
            string VoId = this.principal.GetClaimValue("void", decodedClaims);

            await this.PrintRequest(context, VoId);
        }

        private async Task PrintRequest(ConsumeContext<OperationContextTyped<OrderInitiateDTO>> context, string VoId)
        {
            //OrderInitiateDTO orderInitiate = context.Message.GetModel();
            string contractId = EposContractId.Generate(VoId, EEposRequestType.VfPrint);
            ActivationCallYa activationCall = this.CreateActivationCallYa(contractId);

            XmlSerializer serializer = new XmlSerializer(typeof(syncRetrieveGroupInformation));
            string xml;
            await using (StringWriter stringWriter = new StringWriter())
            {
                XmlWriterSettings settings = new XmlWriterSettings
                {
                    Indent = true,
                    OmitXmlDeclaration = true,
                    Encoding = Encoding.UTF8
                };
                using (XmlWriter xmlWriter = XmlWriter.Create(stringWriter, settings))
                {
                    xmlWriter.WriteStartDocument();
                    xmlWriter.WriteStartElement("requests");
                    xmlWriter.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
                    xmlWriter.WriteAttributeString("xsi", "noNamespaceSchemaLocation", null, "DEU_ASYNC_CALLYA_REQ_2022_002.xsd");

                    serializer.Serialize(xmlWriter, activationCall);

                    xmlWriter.WriteEndElement();
                    xmlWriter.WriteEndDocument();
                }

                xml = stringWriter.ToString();
            }

            using HttpClient httpClient = new HttpClient();

            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(AuthTypes.Bearer, EasyPrincipal.GetToken(EasyPrincipal.GetSystem()));

            using MultipartFormDataContent formContent = new MultipartFormDataContent();

            byte[] xmlBytes = Encoding.UTF8.GetBytes(xml);
            using MemoryStream xmlStream = new MemoryStream(xmlBytes);
            StreamContent xmlContent = new StreamContent(xmlStream);

            xmlContent.Headers.ContentType = new MediaTypeHeaderValue("application/xml");
            formContent.Add(xmlContent, "file", $"{contractId}.xml");

            HttpResponseMessage response = await httpClient.PostAsync($"{EposUrl}/epos", formContent);

            if (!response.IsSuccessStatusCode)
                throw new EasyException(ErrorCodes.Parser.GeneralParserError);
        }

        private ActivationCallYa CreateActivationCallYa(string contractId) => new ActivationCallYa
        {
            ContractId = contractId,
        };
    }
}
