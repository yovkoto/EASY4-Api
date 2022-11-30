namespace Light.Easy.Web.AM.Domain.Models
{
    using Light.Easy.Domain.Common.Utils.Password.Policy;
    using Light.Easy.Domain.Shared.Attributes;

    public class UserRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class UserChangePasswordRequest : UserRequest
    {
        [ValidatePassword(Policy = PasswordPolicies.User)]
        public string PasswordNew { get; set; }
        public string PasswordRepeat { get; set; }
    }

    public class UserChangeStatusRequest : UserRequest
    {
        public int StatusId { get; set; }
    }
}
