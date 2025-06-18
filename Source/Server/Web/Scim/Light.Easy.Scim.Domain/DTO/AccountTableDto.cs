    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;

    namespace Light.Easy.Scim.Domain.DTO
    {
        public class AccountTableDto
        {
            [Required]
            [JsonPropertyName("externalId")]
            public string ExternalId { get; set; }

            [Required]
            [JsonPropertyName("userName")]
            public string UserName { get; set; }

            [Required]
            [JsonPropertyName("firstName")]
            public string FirstName { get; set; }

            [Required]
            [JsonPropertyName("lastName")]
            public string LastName { get; set; }

            [JsonPropertyName("jobTitle")]
            public string JobTitle { get; set; }  // Optional

            [JsonPropertyName("userType")]
            public string UserType { get; set; }  // Optional

            [JsonPropertyName("active")]
            public bool? Active { get; set; }

            [JsonPropertyName("disabled")]
            public bool? Disabled { get; set; }

            [JsonPropertyName("deleted")]
            public bool? Deleted { get; set; }

            [JsonPropertyName("locked")]
            public bool? Locked { get; set; }  // Optional

            [JsonPropertyName("password")]
            public string Password { get; set; }  // Optional

            [EmailAddress]
            [JsonPropertyName("email")]
            public string Email { get; set; }  // Optional

            [Phone]
            [JsonPropertyName("phoneNumber")]
            public string PhoneNumber { get; set; }  // Optional

            [EmailAddress]
            [JsonPropertyName("manager")]
            public string Manager { get; set; }  // Optional

            [EmailAddress]
            [JsonPropertyName("partnerManager")]
            public string PartnerManager { get; set; }  // Optional

            [JsonPropertyName("ouShort")]
            public string OuShort { get; set; }  // Optional

            [JsonPropertyName("ouLong")]
            public string OuLong { get; set; }  // Optional

            [JsonPropertyName("division")]
            public string Division { get; set; }  // Optional
        }
    }
