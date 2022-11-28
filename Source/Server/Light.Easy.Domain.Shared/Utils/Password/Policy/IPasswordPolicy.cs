namespace Light.Easy.Domain.Shared.Utils.Password.Policy
{
    public interface IPasswordPolicy
    {
        int MinLower { get; set; }
        int MinUpper { get; set; }
        int MinSpecial { get; set; }
        int MinLength { get; set; }
        int MaxLength { get; set; }
        bool SpecialAllowed { get; set; }
        string RegEx { get; set; }
        bool PasswordIsValid(string password, out PasswordPolicyError error);
    }
}
