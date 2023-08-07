namespace Light.Easy.Domain.Common.Utils.Password.Policy
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Enums;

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
    }
}
