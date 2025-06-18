namespace Light.Easy.Scim.Domain.DTO
{ 
    public class AccountTableDto
    {
        public string ExternalId { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserType { get; set; }
        public bool? Active { get; set; }
        public bool? Disabled { get; set; }
        public bool? Deleted { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }

}
