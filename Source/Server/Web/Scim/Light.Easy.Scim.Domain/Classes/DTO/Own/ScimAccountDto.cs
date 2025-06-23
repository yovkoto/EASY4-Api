using Light.Easy.Scim.Domain.Classes.Attributes;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Light.Easy.Scim.Domain.Classes.DTO.Own
{
    public class ScimAccountDto
    {
        [AlteringNotAllowed]
        [JsonPropertyName("u_id")]
        public string U_ID { get; set; }

        [AlteringNotAllowed]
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

        [JsonPropertyName("middleName")]
        public string MiddleName { get; set; }  // Optional

        [JsonPropertyName("jobTitle")]
        public string JobTitle { get; set; }  // Optional

        [JsonPropertyName("userType")]
        public string UserType { get; set; }  // Optional

        [AccountStatusFlag]
        [StatusWhenChangedToFalseFlag(nameof(Disabled))]
        [JsonPropertyName("active")]
        public bool? Active { get; set; }

        [AccountStatusFlag]
        [StatusWhenChangedToFalseFlag(nameof(Active))]
        [JsonPropertyName("disabled")]
        public bool? Disabled { get; set; }

        [AccountStatusFlag]
        [StatusWhenChangedToFalseFlag(nameof(Disabled))]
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

        [JsonPropertyName("organization")]
        public string Organization { get; set; }  // Optional

        [JsonPropertyName("department")]
        public string Department { get; set; }  // Optional

        [AlteringNotAllowed]
        [JsonPropertyName("groups")]
        public List<string> Groups { get; set; }

    }
}
