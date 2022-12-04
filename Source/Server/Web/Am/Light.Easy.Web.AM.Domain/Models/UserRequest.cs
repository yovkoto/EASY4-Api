namespace Light.Easy.Web.AM.Domain.Models
{
    using Light.Easy.Domain.Common.Utils.Password.Policy;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Attributes;
    using System.ComponentModel.DataAnnotations;

    public class UserRequest
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        public UserDetails Details { get; set; }
    }

    public class UserChangePasswordRequest : UserRequest
    {
        [Required]
        [ValidatePassword(Policy = PasswordPolicies.User)]
        public string PasswordNew { get; set; }

        [Required]
        public string PasswordRepeat { get; set; }
    }

    public class UserChangeStatusRequest : UserRequest
    {
        public int StatusId { get; set; }
    }
}
