using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Data.DTO
{
    public class ContractDTO
    {
        public string contractId { get; set; }

        public DateTime? created { get; set; }

        public ProductDTO bookedProduct { get; set; }

        public IEnumerable<ProductDTO> bookableProducts { get; set; }

        public IEnumerable<DocumentDTO> documents { get; set; }
    }
}
