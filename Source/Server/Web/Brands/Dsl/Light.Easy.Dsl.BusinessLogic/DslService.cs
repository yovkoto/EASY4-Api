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
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Dsl.BusinessLogic.Abstractions;
    using Light.Easy.Essentials.Epos.Domain.Dsl;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using static Light.Easy.Domain.Common.Constants;
    using AvailabilityRequest = Light.Easy.Essentials.Epos.Domain.Dsl.AvailabilityRequest;
    using CustomerLogin = Light.Easy.Domain.Shared.Models.CustomerLogin;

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

            this.AssignDefault(m, task, context);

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

        private void AssignDefault(object model, string task, EasyOperationService context)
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
            return type switch
            {
                EEposRequestType.DslLogin => new CustomerLoginRequest
                {
                    syncFixedNetGetCustomerData = new FixedNetGetCustomerData()
                    {
                        requestType = "CustomerAndProductData",
                        privateCustomerData = new PrivateCustomerData()
                        {
                            birthdate = process.Customer.Login.Birthday?.ToString("yyyy-MM-dd")
                        },
                        fixedNetPhoneNumber = FixedNetPhoneNumber.Parse(process.Customer.Login.Username)
                    }
                },
                EEposRequestType.DslAvailability => new AvailabilityRequest
                {
                    dslAvailability = new AvailabilityRequest.Availability()
                    {
                        dslCustomerAddress =
                            MappingProfile.MapperInstance.Map<AvailabilityRequest.AvailabilityAddress>(
                                process.Customer.Address)
                    }
                },
                _ => throw new EasyException(ErrorCodes.Container.Dsl.UnknwoModel)
            };
        }
    }
}
