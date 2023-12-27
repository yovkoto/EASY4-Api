using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Light.Easy.Vf.Web")]

namespace Light.Easy.Web.Vf.BusinessLogic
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
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Vf.BusinessLogic.Abstractions;
    using MassTransit;
    using Microsoft.Extensions.Logging;

    public class VfService : IVfService
    {
        private readonly IBus bus;
        private readonly ILogger<VfService> logger;
        private readonly EasyProcessService processService;
        private readonly IMongoService mongo;
        private readonly ICache cache;

        public VfService(
            ICache cache,
            IBus bus,
            ILogger<VfService> logger,
            IMongoService mongo)
        {
            this.cache = cache;
            this.bus = bus;
            this.logger = logger;
            this.mongo = mongo;
        }

        public async Task<EposRequestItem> GetModelAsync(EasyOperationService context)
        {
            var process = context.Current.Model as ProcessDTO;

            string task = await EposContractId.GetNext(this.cache, process.Current.EposId, EEposRequestType.VfLogin);

            return new EposRequestItem()
            {
                TaskId = task,
                OperationId = context.Current.Id,
                Request = new EposCacheItem.EposContent()
                {
                    Model = new Essentials.Epos.Domain.Dsl.CustomerLoginRequest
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
