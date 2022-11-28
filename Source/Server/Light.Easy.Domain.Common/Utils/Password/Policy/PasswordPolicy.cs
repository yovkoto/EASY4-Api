namespace Light.Easy.Domain.Common.Utils.Password.Policy
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    public abstract class PasswordPolicy : IPasswordPolicy
    {
        public int MinLower { get; set; }
        public int MinUpper { get; set; }
        public int MinSpecial { get; set; }
        public int MinLength { get; set; }
        public int MaxLength { get; set; }
        public bool SpecialAllowed { get; set; }
        public string RegEx { get; set; }
        public IEnumerable<char> ForbiddenCharacters { get; set; }

        /// <summary>
        /// Async function which provides additional validation to the already existing rules.
        /// Use the <typeparamref name="PasswordPolicyError"></typeparamref>  <paramref name="AdditionalValidationError"></paramref>
        /// to specify the value returned if the additional validation fails.
        /// </summary>
        public Func<string, Task<bool>> AdditionalValidatonAsync { get; set; }

        /// <summary>
        /// Represents the value returned if <typeparamref name="PasswordPolicyError"></typeparamref>  
        /// <paramref name="AdditionalValidationError"></paramref> function fails.
        /// </summary>
        public PasswordPolicyError AdditionalValidationError { get; set; }

        public PasswordPolicy()
        {
            this.MinLower = 0;
            this.MinUpper = 0;
            this.MinSpecial = 0;
            this.MinLength = 0;
            this.MaxLength = int.MaxValue;
            this.SpecialAllowed = false;
            this.ForbiddenCharacters = new List<char>();
            this.AdditionalValidatonAsync = null;
            this.AdditionalValidationError = PasswordPolicyError.None;
        }

        public virtual bool PasswordIsValid(string password, out PasswordPolicyError error)
        {
            error = PasswordPolicyError.None;

            if (password == null || password.Length == 0)
            {
                error |= PasswordPolicyError.IsEmpty;
            }

            if (password.Count(char.IsUpper) < this.MinUpper)
            {
                error |= PasswordPolicyError.NotEnoughUpperCase;
            }

            if (password.Count(char.IsLower) < this.MinLower)
            {
                error |= PasswordPolicyError.NotEnoughLowerCase;
            }

            var passwordSpecialChars = password.Where(char.IsPunctuation);
            var hasSpecial = passwordSpecialChars.Count() > 0;

            if (!this.SpecialAllowed && hasSpecial)
            {
                error |= PasswordPolicyError.SpecialNotAllowed;
            }

            if (this.SpecialAllowed && this.MinSpecial > 0 && passwordSpecialChars.Count() < this.MinSpecial)
            {
                error |= PasswordPolicyError.NotEnoughSpecial;
            }

            if (this.ForbiddenCharacters.Any(c => passwordSpecialChars.Contains(c)))
            {
                error |= PasswordPolicyError.UnsuportedCharacter;
            }

            if (password.Length < this.MinLength)
            {
                error |= PasswordPolicyError.TooShort;
            }

            if (password.Length > this.MaxLength)
            {
                error |= PasswordPolicyError.TooLong;
            }

            if (this.RegEx != null && this.RegEx != string.Empty && !Regex.IsMatch(password, this.RegEx))
            {
                error |= PasswordPolicyError.RegexFailed;
            }

            if (AdditionalValidatonAsync != null)
            {
                var isValid = AdditionalValidatonAsync.Invoke(password).GetAwaiter().GetResult();
                if (!isValid)
                {
                    error |= this.AdditionalValidationError;
                }
            }

            return error == PasswordPolicyError.None;
        }
    }
}
