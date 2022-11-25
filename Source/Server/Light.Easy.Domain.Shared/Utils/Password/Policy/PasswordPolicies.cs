namespace Light.Easy.Domain.Shared.Utils.Password.Policy
{
    using System.Collections.Generic;

    public static class PasswordPolicies
    {
        public const string User = "user";
        public const string VodafoneCustomer = "vfCustomer";
        public const string OteloCustomer = "oteloCustomer";

        public static Dictionary<string, IPasswordPolicy> Policies = new Dictionary<string, IPasswordPolicy>
        {
            { User, new UserPolicy() }
        };
    }
}
