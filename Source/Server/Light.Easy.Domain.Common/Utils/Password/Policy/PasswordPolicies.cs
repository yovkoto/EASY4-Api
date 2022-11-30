namespace Light.Easy.Domain.Common.Utils.Password.Policy
{
    using System;

    public static class PasswordPolicies
    {
        public const string Default = "default";
        public const string User = "user";
        public const string VodafoneCustomer = "vfCustomer";

        public static IPasswordPolicy GetPolicy(string policy) => policy switch
        {
            User => new UserPolicy(),
            VodafoneCustomer => new VfCustomerPolicy(),
            _ => new PasswordPolicy(),
        };
    }
}
