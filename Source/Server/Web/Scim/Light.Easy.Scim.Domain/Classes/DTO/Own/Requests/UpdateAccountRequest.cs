namespace Light.Easy.Scim.Domain.Classes.DTO.Own.Requests
{
    using Light.Easy.Scim.Domain.Classes.Attributes;
    using System.ComponentModel.DataAnnotations;

    public class UpdateAccountRequest
    {
        [Required]
        public string ExternalId { get; set; }

        [Required]
        public string UserName { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        public string MiddleName { get; set; }  // Optional

        public string JobTitle { get; set; }  // Optional

        public string UserType { get; set; }  // Optional

        [CanBeChangedViaPatchMethod]
        public bool? Active { get; set; } // Optional

        [CanBeChangedViaPatchMethod]
        public bool? Locked { get; set; }  // Optional

        [CanBeChangedViaPatchMethod]
        public bool? Deleted { get; set; } // Optional

        [EmailAddress]
        public string Email { get; set; }  // Optional

        [Phone]
        public string PhoneNumber { get; set; }  // Optional

        [EmailAddress]
        public string Manager { get; set; }  // Optional

        [EmailAddress]
        public string PartnerManager { get; set; }  // Optional

        public string OuShort { get; set; }  // Optional

        public string OuLong { get; set; }  // Optional

        public string Division { get; set; }  // Optional

        public string Organization { get; set; }  // Optional

        public string Department { get; set; }  // Optional
    }
}
