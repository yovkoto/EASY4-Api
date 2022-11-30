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
    }
}
