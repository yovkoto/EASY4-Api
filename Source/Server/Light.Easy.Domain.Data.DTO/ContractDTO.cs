namespace Light.Easy.Domain.Data.DTO
{
    using System;
    using System.Collections.Generic;

    public class ContractDTO
    {
        public string contractId { get; set; }

        public string msisdn { get; set; }

        public DateTime? created { get; set; }

        public ProductDTO bookedProduct { get; set; }

        public IEnumerable<ProductDTO> bookableProducts { get; set; }

        public IEnumerable<DocumentDTO> documents { get; set; }

        /// <summary>
        /// will hold information what is bookable for existing customer
        /// for Vf the NBAs
        /// </summary>
        public List<CustomerActivityDTO> actions { get; set; }
    }
}
