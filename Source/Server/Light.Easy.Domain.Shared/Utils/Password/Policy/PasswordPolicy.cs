namespace Light.Easy.Domain.Shared.Utils.Password.Policy
{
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

        public PasswordPolicy()
        {
            this.MinLower = 0;
            this.MinUpper = 0;
            this.MinSpecial = 0;
            this.MinLength = 0;
            this.MaxLength = int.MaxValue;
            this.SpecialAllowed = false;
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

            var hasSpecial = password.Count(char.IsPunctuation) > 0;
            if (!this.SpecialAllowed && hasSpecial)
            {
                error |= PasswordPolicyError.SpecialNotAllowed;
            }

            if (this.SpecialAllowed && this.MinSpecial > 0 && password.Count(char.IsPunctuation) < this.MinSpecial)
            {
                error |= PasswordPolicyError.NotEnoughSpecial;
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
