namespace Light.Easy.Domain.Data.DTO
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Web.Attributes;

    [Easy3]
    public class UpdateContractRequestDTO : IAutoValidate
    {
        [Required]
        public string BrandId { get; set; }

        [Required]
        public Guid OrderId { get; set; }

        public string EposId { get; set; }

        public string CustomerId { get; set; }

        public string ContractId { get; set; }

        public List<OrderConfigDTO> Config { get; set; }

        public DateTime BookingDate { get; set; }
    }
}
