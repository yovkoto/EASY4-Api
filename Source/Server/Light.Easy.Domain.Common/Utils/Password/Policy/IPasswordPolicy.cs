namespace Light.Easy.Domain.Common.Utils.Password.Policy
{
    using Light.Easy.Domain.Common.Enums;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IPasswordPolicy
    {
        int MinLower { get; set; }
        int MinUpper { get; set; }
        int MinSpecial { get; set; }
        int MinLength { get; set; }
        int MaxLength { get; set; }
        bool SpecialAllowed { get; set; }
        string RegEx { get; set; }
        IEnumerable<char> ForbiddenCharacters { get; set; }
        bool PasswordIsValid(string password, out EPasswordPolicyError error);

        /// <summary>
        /// Async function which provides additional validation to the already existing rules.
        /// Use the <typeparamref name="PasswordPolicyError"></typeparamref>  <paramref name="AdditionalValidationError"></paramref>
        /// to specify the value returned if the additional validation fails.
        /// </summary>
        Func<string, Task<bool>> AdditionalValidatonAsync { get; set; }

        /// <summary>
        /// Represents the value returned if <typeparamref name="PasswordPolicyError"></typeparamref>  
        /// <paramref name="AdditionalValidationError"></paramref> function fails.
        /// </summary>
        EPasswordPolicyError AdditionalValidationError { get; set; }
    }
}
