namespace Light.Easy.Domain.Shared.Utils.Password.Policy
{
    using Light.Easy.Domain.Infrastructure;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.RegularExpressions;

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

        public PasswordPolicy()
        {
            this.MinLower = 0;
            this.MinUpper = 0;
            this.MinSpecial = 0;
            this.MinLength = 0;
            this.MaxLength = int.MaxValue;
            this.SpecialAllowed = false;
            this.ForbiddenCharacters = new List<char>();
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

            return error == PasswordPolicyError.None;
        }
    }
}
