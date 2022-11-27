namespace Light.Easy.Domain.Shared.Utils.Password.Policy
{
    using System.Collections.Generic;

    public static class PasswordPolicies
    {
        public static IPasswordPolicy User = new UserPolicy();
        public static IPasswordPolicy VodafoneCustomer = new VfCustomerPolicy();
        //public const string OteloCustomer = "oteloCustomer";
    }
}
