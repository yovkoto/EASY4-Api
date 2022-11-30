namespace Light.Easy.Domain.Shared.Attributes
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Utils.Password.Policy;
    using System.ComponentModel.DataAnnotations;

    public class ValidatePasswordAttribute : ValidationAttribute
    {
        public string Policy = PasswordPolicies.Default;
        public override bool IsValid(object value)
        {
            var policy = PasswordPolicies.GetPolicy(this.Policy);
            return policy.PasswordIsValid(value.ToString(), out EPasswordPolicyError error);
        }
    }
}
