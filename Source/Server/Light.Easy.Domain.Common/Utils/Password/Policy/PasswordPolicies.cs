namespace Light.Easy.Domain.Common.Utils.Password.Policy
{
    public static class PasswordPolicies
    {
        public static IPasswordPolicy User = new UserPolicy();
        public static IPasswordPolicy VodafoneCustomer = new VfCustomerPolicy();
    }
}
