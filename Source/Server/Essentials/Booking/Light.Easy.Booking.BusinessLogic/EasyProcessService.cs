namespace Light.Easy.Booking.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO.Mongo;
    using Light.Easy.Domain.Shared.Brand;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Models.DTO.Booking;

    public class EasyProcessService : IDisposable
    {
        private readonly IMongoService mongo;

        private ProcessDTO process;

        public EasyProcessService(
            IMongoService mongo,
            ProcessDTO process = null)
        {
            this.mongo = mongo;

            this.process = process;
        }

        public ProcessDTO Current { get { return this.process; } }

        public static ProcessDTO Create(
            EBusinessCase bc,
            EActivationType at)
        {
            return new ProcessDTO()
            {
                Creator = username,
                BusinessCase = bc,
                Orders = new List<OrderDTO>()
                {
                    new OrderDTO()
                    {
                        BusinessCase = bc,
                        ActivationType = at,
                        EposId = EposContractId.GetOrderId(username, 0)
                    }
                }
            };
        }

        public static ProcessDTO CreateLogin(Easy.Domain.Security.OperationContextTyped<CustomerLogin> context) => EasyProcessService.Create(EBusinessCase.login, EActivationType.undefined);

        /// <summary>
        /// Will store the data inside mongo.
        /// </summary>
        public void Dispose() => ProcessMG.Auto(this.mongo, this.process).Wait();
    }
}
