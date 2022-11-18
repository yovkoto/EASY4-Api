namespace Light.Easy.Web.AM.Domain.Models
{
    public class UserRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class UserChangePasswordRequest : UserRequest
    {
        public string PasswordNew { get; set; }
        public string PasswordRepeat { get; set; }
    }
}
