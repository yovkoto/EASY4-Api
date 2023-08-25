using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Light.Easy.EposParser.Web")]

namespace Light.Easy.EposParser.BusinessLogic
{
    using System.IO;
    using System.Threading.Tasks;
    using System.Xml;
    using System.Xml.XPath;
    using Light.Easy.Domain.Shared.Brand;
    using Light.Easy.Dsl.Domain.Dtos.Responses;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using Microsoft.Extensions.Logging;

    internal class ParserService : Abstractions.IParserService
    {
        private readonly IBus bus;
        private readonly ILogger<ParserService> logger;

        public ParserService(IBus bus, ILogger<ParserService> logger)
        {
            this.bus = bus;
            this.logger = logger;
        }

        public async Task Parse(IEposOutputMessage eposOutputMessage)
        {
            string orderId = eposOutputMessage.OrderId;
            this.logger.LogTrace($"Start parsing orderId: {orderId}");

            int requestTypeStr = int.Parse(orderId.Split(new char[] { '-' }, System.StringSplitOptions.RemoveEmptyEntries)[1]);
            EEposRequestType requestType = (EEposRequestType)requestTypeStr;
            XmlDocument doc = new XmlDocument();
            using (var ms = new MemoryStream(await eposOutputMessage.Xml.Value))
            {
                doc.Load(ms);
                XPathNavigator navigator = doc.CreateNavigator();
                if (requestType == EEposRequestType.DslLogin)
                {
                    if (!eposOutputMessage.HasError)
                    {
                        var response = new LoginCustomerResponseDto();
                        response.OrderId = orderId;
                        response.Firstname = navigator.SelectSingleNode("/responses/syncFixedNetGetCustomerData/customerInformation/customerInformationData/customerAsIs/mainPrivateCustomer/individual/forename").Value;
                        response.Surname = navigator.SelectSingleNode("/responses/syncFixedNetGetCustomerData/customerInformation/customerInformationData/customerAsIs/mainPrivateCustomer/individual/name").Value;

                        await this.bus.Publish<LoginCustomerResponseDto>(response);
                    }
                    else
                    {
                        throw new System.NotImplementedException(); // TODO: error handling
                    }
                }
            }
        }
    }
}
