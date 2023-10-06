using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Light.Easy.Dsl.Web")]

namespace Light.Easy.Dsl.BusinessLogic
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml;
    using System.Xml.Serialization;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Brand;
    using Light.Easy.Epos.Domain.Messaging;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.Extensions.Logging;

    internal class DslService : Abstractions.IDslService
    {
        private readonly IBus bus;
        private readonly ILogger<DslService> logger;

        public DslService(IBus bus, ILogger<DslService> logger)
        {
            this.bus = bus;
            this.logger = logger;
        }

        public static Stream ToXmlStream(OperationContextTyped<CustomerDTO> dto, string orderId)
        {
            var phoneParts = dto.GetModel().Login.Username.Split(new char[] { '-' }, StringSplitOptions.RemoveEmptyEntries);
            var req = new Domain.Xml.CustomerLogin()
            {
                syncFixedNetGetCustomerData = new Domain.Xml.FixedNetGetCustomerData()
                {
                    orderId = orderId,
                    requestType = "CustomerAndProductData",
                    voId = dto.PrincipalDTO.VoId,
                    privateCustomerData = new Domain.Xml.PrivateCustomerData()
                    {
                        birthdate = dto.GetModel().Login.Birthday?.ToString("yyyy-MM-dd")
                    },
                    fixedNetPhoneNumber = new Domain.Xml.FixedNetPhoneNumber()
                    {
                        areaCode = phoneParts[0],
                        localNumber = string.Join(string.Empty, phoneParts.Skip(1))
                    }
                }
            };

            var ms = new MemoryStream();
            using (StreamWriter sw = new StreamWriter(ms, new UTF8Encoding(false), 1024, true)) // false ensures no BOM
            using (XmlWriter writer = XmlWriter.Create(sw))
            {
                var serializerNamespaces = new XmlSerializerNamespaces();
                serializerNamespaces.Add("xsi", "http://www.w3.org/2001/XMLSchema-instance");

                XmlSerializer xs = new XmlSerializer(req.GetType());
                xs.Serialize(writer, req, serializerNamespaces);
                writer.Flush();

                // writer.WriteStartDocument();
                // writer.WriteStartElement("requests");
                // writer.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
                // writer.WriteAttributeString("noNamespaceSchemaLocation", "http://www.w3.org/2001/XMLSchema-instance", "ENG_SYNC_FIXEDNET_CUSTDATA_REQ_2011_002.xsd");
                // writer.WriteStartElement("syncFixedNetGetCustomerData");
                // writer.WriteElementString("orderId", dto.OrderId);
                // writer.WriteElementString("voId", dto.Void);
                // writer.WriteElementString("requestType", "CustomerAndProductData");
                // writer.WriteStartElement("fixedNetPhoneNumber");
                // writer.WriteElementString("areaCode", dto.AreaCode);
                // writer.WriteElementString("localNumber", dto.LocalNumber);
                // writer.WriteEndElement(); // fixedNetPhoneNumber
                // writer.WriteStartElement("privateCustomerData");
                // writer.WriteElementString("birthdate", dto.BirthDate.ToString("yyyy-MM-dd"));
                // writer.WriteEndElement(); // privateCustomerData
                // writer.WriteEndElement(); // syncFixedNetGetCustomerData
                // writer.WriteEndElement(); // requests
                // writer.WriteEndDocument();
            }

            // Go to the start of the MemoryStream before reading it
            ms.Seek(0, SeekOrigin.Begin);

            return ms;
        }

        public async Task<string> LoginCustomer(OperationContextTyped<CustomerDTO> request)
        {
            string orderId = EposContractId.Generate(request.PrincipalDTO.VoId, EEposRequestType.DslLogin);

            var ms = ToXmlStream(request, orderId);

            await this.bus.Publish<IInitialEposRequestMessage>(new
            {
                FileName = orderId,
                Requestor = "TODO", // TODO: the ip of the requestor
                Xml = ms,
                InputCreated = DateTime.Now,
            });

            return orderId;
        }
    }
}
