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
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Brand;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Dsl.BusinessLogic.Abstractions;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Epos.Domain.Messaging;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.Extensions.Logging;

    internal class DslService : IDslService
    {
        private readonly IBus bus;
        private readonly ILogger<DslService> logger;
        private readonly EasyProcessService processService;
        private readonly IMongoService mongo;
        private readonly ICache cache;

        public DslService(
            ICache cache,
            IBus bus,
            ILogger<DslService> logger,
            IMongoService mongo)
        {
            this.cache = cache;
            this.bus = bus;
            this.logger = logger;
            this.mongo = mongo;
        }

        public static Stream ToXmlStream(OperationContextTyped<CustomerLogin> dto, string orderId)
        {
            var phoneParts = dto.GetModel().Username.Split(new char[] { '-' }, StringSplitOptions.RemoveEmptyEntries);

            var req = new Domain.Xml.CustomerLogin()
            {
                syncFixedNetGetCustomerData = new Domain.Xml.FixedNetGetCustomerData()
                {
                    orderId = orderId,
                    requestType = "CustomerAndProductData",
                    voId = dto.PrincipalDTO.VoId,
                    privateCustomerData = new Domain.Xml.PrivateCustomerData()
                    {
                        birthdate = dto.GetModel().Birthday?.ToString("yyyy-MM-dd")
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
            }

            // Go to the start of the MemoryStream before reading it
            ms.Seek(0, SeekOrigin.Begin);

            return ms;
        }

        //public async Task<string> LoginCustomer(OperationContextTyped<CustomerLogin> context)
        //{
        //    using (var proc = new EasyProcessService(this.mongo, this.cache, EasyProcessService.CreateLogin(context)))
        //    {
        //        string orderId = await EposContractId.GetNext(this.cache, proc.Process.Current.EposId, EEposRequestType.DslLogin);

        //        var ms = ToXmlStream(context, orderId);

        //        await this.bus.Publish<IInitialEposRequestMessage>(new
        //        {
        //            FileName = orderId,
        //            Requestor = "TODO",
        //            Xml = ms,
        //            InputCreated = DateTime.Now,
        //        });

        //        return orderId;
        //    }
        //}

        public async Task<EposRequestItem> GetModelAsync(EasyOperationService context)
        {
            var process = context.Current.Model as ProcessDTO;

            string task = await EposContractId.GetNext(this.cache, process.Current.EposId, EEposRequestType.DslLogin);

            return new EposRequestItem()
            {
                TaskId = task,
                OperationId = context.Current.Id,
                Request = new EposCacheItem.EposContent()
                {
                    Model = new Essentials.Epos.Domain.Dsl.CustomerLogin
                    {
                        syncFixedNetGetCustomerData = new Essentials.Epos.Domain.Dsl.FixedNetGetCustomerData()
                        {
                            orderId = task,
                            requestType = "CustomerAndProductData",
                            voId = context.Current.GetPrincipal().VoId,
                            privateCustomerData = new Essentials.Epos.Domain.Dsl.PrivateCustomerData()
                            {
                                birthdate = process.Customer.Login.Birthday?.ToString("yyyy-MM-dd")
                            },
                            fixedNetPhoneNumber = Essentials.Epos.Domain.Dsl.FixedNetPhoneNumber.Parse(process.Customer.Login.Username)
                        }
                    }
                }
            };
        }
    }
}
