namespace Light.Easy.Booking.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO.Mongo;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Brand;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.CheckAvailability;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Models.DTO.Booking;

    public class EasyProcessService : IDisposable
    {
        private readonly IMongoService mongo;
        private readonly ICache cache;
        private ProcessDTO process;

        public EasyProcessService(
            IMongoService mongo,
            ICache cache,
            ProcessDTO process)
        {
            this.mongo = mongo;
            this.cache = cache;
            this.process = process;
        }

        public ProcessDTO Process
        {
            get { return this.process; }
        }

        public static ProcessDTO Create(
            OperationContext context,
            EBusinessCase bc,
            EActivationType at)
        {
            return new ProcessDTO()
            {
                Id = Guid.NewGuid(),
                Creator = context.Creator,
                BusinessCase = bc,
                OperationId = context.Id,
                Orders = new List<OrderDTO>()
                {
                    new OrderDTO()
                    {
                        BusinessCase = bc,
                        ActivationType = at,
                        EposId = EposContractId.GetOrderId(context.Creator, 0)
                    }
                }
            };
        }

        public static ProcessDTO CreateLogin(OperationContext context)
        {
            var proc = EasyProcessService.Create(context, EBusinessCase.login, EActivationType.undefined);

            proc.Customer = new CustomerDTO()
            {
                Login = (CustomerLogin)context.GetInitialModel()
            };

            return proc;
        }

        /// <summary>
        /// Will create a <see cref="ProcessDTO"/> responsible for an availability.
        /// </summary>
        /// <param name="context"><see cref="OperationContext"/>.</param>
        /// <returns><see cref="ProcessDTO"/>.</returns>
        public static ProcessDTO CreateAvailability(OperationContext context)
        {
            var proc = EasyProcessService.Create(context, EBusinessCase.availability, EActivationType.undefined);

            proc.Customer = new CustomerDTO()
            {
                Address = ((AvailabilityRequest)context.GetInitialModel()).Address
            };

            return proc;
        }

        /// <summary>
        /// Will store the data inside mongo.
        /// </summary>
        public void Dispose() => ProcessMG.AutoAsync(this.mongo, this.process).Wait();
    }
}
