namespace Light.Easy.Web.Vf.Messaging
{
    using Easy.Domain.Common.Context;
    using System.IO;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Xml;
    using System.Xml.Serialization;
    using GreenPipes;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Brand;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels;
    using Light.Easy.Web.Vf.Domain.Xml.Subhandy;
    using Light.Easy.Web.Vf.Domain.Xml.SyncRetrieveGroupInformation;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using System.Collections.Generic;   
    using static Light.Easy.Domain.Common.Constants;

    public class GetLoginDataConsumerDefinition : MassTransit.Definition.ConsumerDefinition<LoginDataConsumer>
    {
        private const int RetryCount = 3;
        private const int RetryInterval = 3_000;

        public GetLoginDataConsumerDefinition()
        {
            this.EndpointName = "get-login-data-vf";
        }

        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<LoginDataConsumer> consumerConfigurator)
        {
            endpointConfigurator.UseMessageRetry(r => r.Interval(RetryCount, RetryInterval));

            base.ConfigureConsumer(endpointConfigurator, consumerConfigurator);
        }
    }

    public class LoginDataConsumer : IConsumer<OperationContextTyped<CustomerDTO>>
    {
        //add this epos url to config file
        private static readonly string EposUrl =
            ContainerContext.Current.GetContainer(Easy.Domain.Common.Constants.Containers.Epos).Url;
        private readonly ICache cache;
        private readonly EasyPrincipal principal;

        public LoginDataConsumer(ICache cache)
        {
            this.cache = cache;
            this.principal = new EasyPrincipal();
        }

        public async Task Consume(ConsumeContext<OperationContextTyped<CustomerDTO>> context)
        {
            CustomerDTO customer = context.Message.GetModel();
            if (customer.Login.BrandType != BrandKeys.Vodafone || customer.Login.EposRequestType != EEposRequestType.VfLogin)
                return;

            context.Message.Unwrap();
            // I am using sleep because the call is so fast that the subhandy have the same order id as groupinformation and I get error from the xml 
            Thread.Sleep(1000);

            string token = context.Message.Headers.TryGetValue("token", out var tokenValue)
                ? tokenValue as string
                : null;

            Dictionary<string, string> decodedClaims = principal.DecodeJwtToken(token);
            string VoId = this.principal.GetClaimValue("void", decodedClaims);

            await this.GetSyncRetrieveGroupInformation(context, VoId);
        }

        private async Task GetSyncRetrieveGroupInformation(ConsumeContext<OperationContextTyped<CustomerDTO>> context, string VoId)
        {
            CustomerDTO customer = context.Message.GetModel();
            string contractId = EposContractId.Generate(VoId, EEposRequestType.VfLogin);
            syncRetrieveGroupInformation syncRetrieveGroupInformation = new syncRetrieveGroupInformation
            {
                orderId = contractId,
                voId = VoId,
                CustomerInformation = new CustomerInformation
                {
                    SubscriberNumber = new MobileNumber
                    {
                        MSISDN = customer.Login.Username,
                        NDC = customer.Login.CustomerId,
                    }
                }
            };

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
                    xmlWriter.WriteAttributeString("xsi", "noNamespaceSchemaLocation", null, "ENG_SYNC_RETRIEVE_GROUP_INFO_REQ_2014_001.xsd");

                    serializer.Serialize(xmlWriter, syncRetrieveGroupInformation);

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

            // I am using sleep because the call is so fast that the subhandy have the same order id as groupinformation and I get error from the xml 
            Thread.Sleep(1000);
            await this.GetSubHandyUndOderKundendaten(context, VoId);
        }

        private async Task GetSubHandyUndOderKundendaten(ConsumeContext<OperationContextTyped<CustomerDTO>> context, string VoId)
        {
            CustomerDTO customer = context.Message.GetModel();
            SubHandyUndOderKundendaten subHandyUndOderKundendaten = new SubHandyUndOderKundendaten
            {
                AuftragsId = EposContractId.Generate(VoId, EEposRequestType.VfLogin),
                VerkaeuferName = customer.Login.Username,
                mobileNumber = new MobileNumber
                {
                    MSISDN = customer.Login.Username,
                    NDC = customer.Login.CustomerId
                },
                VOId = VoId,
                Kennwort = customer.Login.Password,
                AbfrageWunsch = new AbfrageWunsch
                {
                    Kundendaten = new Kundendaten(),
                    PartnerkarteUndZusatzdaten = new PartnerkarteUndZusatzdaten(),
                    Subhandydaten = new Subhandydaten(),
                    Tarifliste = new Tarifliste(),
                },
            };

            XmlSerializer serializer = new XmlSerializer(typeof(SubHandyUndOderKundendaten));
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
                    xmlWriter.WriteStartElement("Auftraege");
                    xmlWriter.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
                    xmlWriter.WriteAttributeString("xsi", "noNamespaceSchemaLocation", null, "DEU_ASYNC_SUBHANDY_KUNDENDATEN_REQ_2022_002.xsd");

                    serializer.Serialize(xmlWriter, subHandyUndOderKundendaten);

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
            formContent.Add(xmlContent, "file", $"{subHandyUndOderKundendaten.AuftragsId}.xml");

            HttpResponseMessage response = await httpClient.PostAsync($"{EposUrl}/epos", formContent);

            if (!response.IsSuccessStatusCode)
                throw new EasyException(ErrorCodes.Parser.GeneralParserError);

            await this.cache.SetObjectAsync("LoginData", context.Message);
        }
    }
}
