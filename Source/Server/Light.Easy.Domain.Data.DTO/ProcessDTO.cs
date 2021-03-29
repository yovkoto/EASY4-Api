namespace Light.Easy.Models.DTO.Booking
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using System;
    using System.Collections.Generic;

    public class ProcessDTO : BaseModelContext<Guid>, IContainsError
    {

        public Guid operationId { get; set; }

        public List<OrderDTO> orders { get; set; }

        public CustomerDTO customer { get; set; }
    }
}
