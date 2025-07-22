namespace Light.Easy.Models.DTO.Booking
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Shared.Models;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class ProcessDTO : BaseModelContext<Guid>, IContainsError, IHasCreator
    {
        public Guid OperationId { get; set; }

        public Guid? ParentId { get; set; }

        public EBusinessCase BusinessCase { get; set; }

        public string CsInitiateId { get; set; }

        public string CsConfirmId { get; set; }

        public List<OrderDTO> Orders { get; set; }

        public CustomerDTO Customer { get; set; }

        /// <summary>
        /// needed to differentiate which order is being processed in the current scope, in case of multiple orders delivered.
        /// </summary>
        public Guid? ProcessOrder { get; set; }

        public bool IsCrossSelling { get; set; }

        /// <summary>
        /// Gets: Will deliver the OrderDTO specified by ProcessOrder, or the first one.
        /// </summary>
        [JsonIgnore]
        public OrderDTO Current
        {
            get
            {
                if (this.ProcessOrder.HasValue)
                {
                    return this.Orders.Where(x => x.Id == this.ProcessOrder.Value).FirstOrDefault();
                }
                else if (this.Orders != null && this.Orders.Count == 1)
                {
                    return this.Orders[0];
                }

                return null;
            }
        }

        public CustomerLogin GetLogin() => new CustomerLogin()
        {
            Username = this.Customer.Contracts[0].Msisdn,
            Password = this.Customer.Password
        };

        public bool HasActivationType(EActivationType type)
        {
            if (this.Orders != null)
            {
                return this.Orders.Where(x => x.ActivationType == type).Count() > 0;
            }

            return false;
        }

        public bool HasOneBusinesscase(EBusinessCase singleCase)
        {
            if (this.Orders == null || this.Orders.Count == 0)
            {
                return false;
            }

            return this.Orders.Count == 1 && this.Orders.Where(x => x.BusinessCase == singleCase).Count() == 1;
        }
    }

    public class OrderConfirmDTO : OrderInitiateDTO
    {
        /// <summary>
        /// used only for otelo
        /// </summary>
        public bool ContractSummaryConfirmed { get; set; }
    }

    public class OrderInitiateDTO
    {
        public Guid OrderId { get; set; }
    }
}
