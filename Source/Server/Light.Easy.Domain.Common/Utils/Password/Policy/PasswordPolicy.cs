namespace Light.Easy.Domain.Common.Utils.Password.Policy
{
    using Light.Easy.Domain.Common.Enums;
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
        public Func<string, Task<bool>> AdditionalValidatonAsync { get; set; }
        public EPasswordPolicyError AdditionalValidationError { get; set; }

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
            this.AdditionalValidationError = EPasswordPolicyError.None;
        }

        public virtual bool PasswordIsValid(string password, out EPasswordPolicyError error)
        {
            error = EPasswordPolicyError.None;

            if (password == null || password.Length == 0)
            {
                error |= EPasswordPolicyError.IsEmpty;
            }

            if (password.Count(char.IsUpper) < this.MinUpper)
            {
                error |= EPasswordPolicyError.NotEnoughUpperCase;
            }

            if (password.Count(char.IsLower) < this.MinLower)
            {
                error |= EPasswordPolicyError.NotEnoughLowerCase;
            }

            var passwordSpecialChars = password.Where(char.IsPunctuation);
            var hasSpecial = passwordSpecialChars.Count() > 0;

            if (!this.SpecialAllowed && hasSpecial)
            {
                error |= EPasswordPolicyError.SpecialNotAllowed;
            }

            if (this.SpecialAllowed && this.MinSpecial > 0 && passwordSpecialChars.Count() < this.MinSpecial)
            {
                error |= EPasswordPolicyError.NotEnoughSpecial;
            }

            if (this.ForbiddenCharacters.Any(c => passwordSpecialChars.Contains(c)))
            {
                error |= EPasswordPolicyError.UnsuportedCharacter;
            }

            if (password.Length < this.MinLength)
            {
                error |= EPasswordPolicyError.TooShort;
            }

            if (password.Length > this.MaxLength)
            {
                error |= EPasswordPolicyError.TooLong;
            }

            if (this.RegEx != null && this.RegEx != string.Empty && !Regex.IsMatch(password, this.RegEx))
            {
                error |= EPasswordPolicyError.RegexFailed;
            }

            if (AdditionalValidatonAsync != null)
            {
                var isValid = AdditionalValidatonAsync.Invoke(password).GetAwaiter().GetResult();
                if (!isValid)
                {
                    error |= this.AdditionalValidationError;
                }
            }

            return error == EPasswordPolicyError.None;
        }
    }
}
