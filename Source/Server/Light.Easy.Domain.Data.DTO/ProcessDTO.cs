namespace Light.Easy.Models.DTO.Booking
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Shared.Models;
    using System;
    using System.Collections.Generic;

    public class ProcessDTO : BaseModelContext<Guid>, IContainsError
    {
        public Guid operationId { get; set; }

        public Guid? parentId { get; set; }

        public EBusinessCase businessCase { get; set; }
        
        public List<OrderDTO> orders { get; set; }

        public CustomerDTO customer { get; set; }

        public CustomerLogin GetLogin() => new CustomerLogin()
        {
            username = customer.contracts[0].msisdn,
            password = customer.password
        };
    }

    public class ProcessConfirmDTO
    { 
        public Guid orderId { get; set; }

        public bool contractSummaryConfirmed { get; set; }
    }
}
