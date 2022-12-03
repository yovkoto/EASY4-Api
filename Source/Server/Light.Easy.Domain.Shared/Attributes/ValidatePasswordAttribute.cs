namespace Light.Easy.Domain.Shared.Attributes
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Utils.Password.Policy;
    using Light.Easy.Domain.Infrastructure;
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Text;

    public class ValidatePasswordAttribute : ValidationAttribute
    {
        public string Policy = PasswordPolicies.Default;
        private EPasswordPolicyError Error = EPasswordPolicyError.None;

        public override bool IsValid(object value)
        {
            if (value == null)
            {
                return false;
            }
            var policy = PasswordPolicies.GetPolicy(this.Policy);
            return policy.PasswordIsValid(value.ToString(), out this.Error);
        }

        public override string FormatErrorMessage(string name)
        {
            var stringBuilder = new StringBuilder();
            var flags = (EPasswordPolicyError[])Enum.GetValues(typeof(EPasswordPolicyError));

            foreach (var flag in flags.Except(new EPasswordPolicyError[] { EPasswordPolicyError.None }))
            {
                if (this.Error.HasFlag(flag))
                {
                    stringBuilder.Append($"{PasswordPolicies.GetPolicyErrorText(flag)}{PasswordPolicies.SubErrorSeparator}");
                }
            }

            return stringBuilder.ToString().TrimEnd(PasswordPolicies.SubErrorSeparator);
        }
    }
}
