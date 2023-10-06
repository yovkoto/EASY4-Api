namespace Light.Easy.Booking.BusinessLogic
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Models.DTO.Booking;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class ProcessService : IDisposable
    {
        private readonly IMongoService mongo;

        public ProcessService(IMongoService mongo)
        {
            this.mongo = mongo;
        }

        public static ProcessDTO Create(
            string username,
            EBusinessCase bc)
        {
            return new ProcessDTO()
            {
                Creator = username,
                BusinessCase = bc,
                Orders = new List<OrderDTO>()
                { 
                    
                }
            };
        }

        public void Dispose()
        { 
        }
    }
}
