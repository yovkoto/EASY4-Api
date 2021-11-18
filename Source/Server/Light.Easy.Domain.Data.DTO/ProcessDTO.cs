namespace Light.Easy.Models.DTO.Booking
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Shared.Models;
    using System;
    using System.Linq;
    using System.Collections.Generic;

    public class ProcessDTO : BaseModelContext<Guid>, IContainsError
    {
        public Guid OperationId { get; set; }

        public Guid? ParentId { get; set; }

        public EBusinessCase BusinessCase { get; set; }
        
        public List<OrderDTO> Orders { get; set; }

        public CustomerDTO Customer { get; set; }

        public bool isCrossSelling { get; set; }

        public EEasy3LogicalBusinessCasesForCS eEasy3LogicalBusinessCasesForCS { get; set; } //unify what the portal can do a mix of BC and AT easy3

        public CustomerLogin GetLogin() => new CustomerLogin()
        {
            Username = Customer.Contracts[0].Msisdn,
            Password = Customer.Password
        };

        public bool HasActivationType(EActivationType type) {
            if (this.Orders != null)
                return this.Orders.Where(x => x.ActivationType == type).Count() > 0;

            return false;
        }
    }

    public class ProcessConfirmDTO
    { 
        public Guid orderId { get; set; }

        public bool contractSummaryConfirmed { get; set; }
    }
}
