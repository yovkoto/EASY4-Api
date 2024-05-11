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
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Brand;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Dsl.BusinessLogic.Abstractions;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Epos.Domain.Messaging;
    using Light.Easy.Essentials.Epos.Domain.Dsl;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using static Light.Easy.Domain.Common.Constants;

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
                    //voId = dto.PrincipalDTO.VoId,
                    privateCustomerData = new Domain.Xml.PrivateCustomerData()
                    {
                        birthdate = dto.GetModel().Birthday?.ToString(Defaults.DefaultDateFormatIso)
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

        public async Task<EposRequestItem> GetModelAsync(EEposRequestType type, EasyOperationService context)
        {
            var process = context.Current.Model as ProcessDTO;

            string task = await EposContractId.GetNext(this.cache, process.Current.EposId, type);

            var m = this.PrepareModel(task, process, type);

            this.AssingDefault(m, task, context);

            return new EposRequestItem()
            {
                TaskId = task,
                OperationId = context.Current.Id,
                Request = new EposContent()
                {
                    Model = m
                }
            };
        }

        private void AssingDefault(object model, string task, EasyOperationService context)
        {
            if (model is DslEposModel)
            {
                var inner = (model as DslEposModel).GetInner();

                inner.OrderId = task;

                inner.Void = context.Current.GetPrincipal().VoId;
            }
            else
            {
                throw new EasyException(ErrorCodes.App.UnsupportedModel);
            }
        }

        private object PrepareModel(
            string task,
            ProcessDTO process,
            EEposRequestType type)
        {
            switch (type)
            {
                case EEposRequestType.DslLogin:
                    return new Essentials.Epos.Domain.Dsl.CustomerLoginRequest
                    {
                        syncFixedNetGetCustomerData = new Essentials.Epos.Domain.Dsl.FixedNetGetCustomerData()
                        {
                            requestType = "CustomerAndProductData",
                            privateCustomerData = new Essentials.Epos.Domain.Dsl.PrivateCustomerData()
                            {
                                birthdate = process.Customer.Login.Birthday?.ToString("yyyy-MM-dd")
                            },
                            fixedNetPhoneNumber = Essentials.Epos.Domain.Dsl.FixedNetPhoneNumber.Parse(process.Customer.Login.Username)
                        }
                    };
                case EEposRequestType.DslAvailability:
                    return new Essentials.Epos.Domain.Dsl.AvailabilityRequest
                    {
                        dslAvailability = new Essentials.Epos.Domain.Dsl.Availability
                        {
                            dslCustomerAddress = MappingProfile.MapperInstance.Map<AvailabilityAddress>(process.Customer.Address)
                        }
                    };
                default:
                    throw new EasyException(ErrorCodes.Container.Dsl.UnknwoModel);
            }
        }
    }
}
