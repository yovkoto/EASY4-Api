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

        public virtual bool PasswordIsValid(string password)
        {
            if (password == null ||
                password.Count(char.IsUpper) < this.MinUpper ||
                password.Count(char.IsLower) < this.MinLower ||
                (this.SpecialAllowed && this.MinSpecial > 0 && password.Count(char.IsPunctuation) < this.MinSpecial) ||
                password.Length < this.MinLength ||
                password.Length > this.MaxLength)
            {
                return false;
            }

            // This should be the last check because in this case the regex is an additional check to the other rules
            if (this.RegEx != null && this.RegEx != string.Empty)
            {
                return Regex.IsMatch(password, this.RegEx);
            }

            return true;
        }
    }
}
