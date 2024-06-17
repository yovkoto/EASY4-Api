namespace Light.Easy.Domain.Shared.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Brand;

    public class CustomerLogin
    {
        /// <summary>
        /// for otelo and vf it is the msisdn / for dsl its 211-6987873 211 is the AreaCode.
        /// </summary>
        public string Username { get; set; }

        public string Password { get; set; }

        public DateTime? Birthday { get; set; }

        // when Type is equal to ECustomerLoginType.mtan
        public string? Mtan { get; set; }

        public ECustomerLoginType Type { get; set; }

        public string CustomerId { get; set; }

        public string BrandId { get; set; } = string.Empty;

        public EEposRequestType EposRequestType { get; set; }

        public string SkipReason { get; set; }
    }

    // todo: (2024-06-04 sm) -> use this model for validation.
    public class CustomerLoginSkip : CustomerLogin
    {
        [Required]
        public string SkipReason { get; set; }
    }
}
