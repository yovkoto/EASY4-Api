namespace Light.Easy.Web.AM.Domain.Models
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Utils.Password.Policy;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Attributes;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class UsernameRequest
    {
        [Required]
        public string Username { get; set; }
    }

    public class UserLoginRequest : UsernameRequest
    {
        [Required]
        public string Password { get; set; }

        public UserDetails Details { get; set; }
    }

    public class UserActivationRequest
    {
        public Guid Id { get; set; }

        public string Username { get; set; }

        [Required]
        public string Void { get; set; }

        public UserRequiredFieldsRequest UserInfo { get; set; }
    }

    public class UserDeactivationRequest : UsernameRequest
    {
        [Required]
        public string Void { get; set; }
    }

    public class UserChangePasswordRequest : UserLoginRequest, IAutoValidate
    {
        [Required]
        [ValidatePassword(Policy = PasswordPolicies.User)]
        public string PasswordNew { get; set; }

        [Required]
        public string PasswordRepeat { get; set; }
    }

    public class UserChangeStatusRequest : UserLoginRequest
    {
        public int StatusId { get; set; }
    }

    public class UserRequiredFieldsRequest
    {
        [Required]
        public string FirstName { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Mobile { get; set; }
    }
}
