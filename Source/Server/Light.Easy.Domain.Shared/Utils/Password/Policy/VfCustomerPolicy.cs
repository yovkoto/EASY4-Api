namespace Light.Easy.Domain.Shared.Utils.Password.Policy
{
    public class VfCustomerPolicy : PasswordPolicy
    {
        public VfCustomerPolicy()
        {
            this.MaxLength = 8;
            this.RegEx = "/^([a-zA-Z0-9])\\w+$/";
        }
    }
}
