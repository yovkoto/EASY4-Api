namespace Light.Easy.Domain.Data.DTO
{
    using System;
    using System.Collections.Generic;

    public class ContractDTO
    {
        public int id { get; set; }

        public string contractId { get; set; }

        public string msisdn { get; set; }

        public DateTime? created { get; set; }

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
