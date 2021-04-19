namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using System;
    using System.Collections.Generic;

    public class ContractDTO : BaseModelContext<int>, IContainsError
    {
        public string contractId { get; set; }

        public string msisdn { get; set; }

        /// <summary>
        /// used for otelo to store the unique id of the remote activation
        /// </summary>
        public string remoteProcessId { get; set; }

        public string remoteCustomerId { get; set; }

        public Guid? orderId { get; set; }

        public DateTime? contractStartDate { get; set; }

        public string contractPeriod { get; set; }

        public ProductDTO bookedProduct { get; set; }

        public List<ProductDTO> bookableProducts { get; set; }

        /// <summary>
        /// if customer is PUA then we dont have hardware, options should be delivered here
        /// </summary>
        public List<OptionDTO> bookableOptions { get; set; }

        public IEnumerable<DocumentDTO> documents { get; set; }

        public ConsumptionDTO consumption { get; set; }

        /// <summary>
        /// will hold information what is bookable for existing customer
        /// for Vf the NBAs
        /// </summary>
        public List<CustomerActivityDTO> actions { get; set; }

        public TopupDTO topup { get; set; }
    }
}
