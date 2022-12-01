namespace Light.Easy.Domain.Common.Utils.Password.Policy
{
    using Light.Easy.Domain.Common.Enums;

    public static class PasswordPolicies
    {
        public const string Default = "default";
        public const string User = "user";
        public const string VodafoneCustomer = "vfCustomer";
        public const char SubErrorSeparator = '-';

        public static IPasswordPolicy GetPolicy(string policy) => policy switch
        {
            User => new UserPolicy(),
            VodafoneCustomer => new VfCustomerPolicy(),
            _ => new PasswordPolicy(),
        };

        public static string GetPolicyErrorText(EPasswordPolicyError error) => error switch
        {
            EPasswordPolicyError.TooShort => "TooShort",
            EPasswordPolicyError.TooLong => "TooLong",
            EPasswordPolicyError.NotEnoughUpperCase => "NotEnoughUpperCase",
            EPasswordPolicyError.NotEnoughLowerCase => "NotEnoughLowerCase",
            EPasswordPolicyError.NotEnoughDigits => "NotEnoughDigits",
            EPasswordPolicyError.NotEnoughSpecial => "NotEnoughSpecial",
            EPasswordPolicyError.IsSequence => "IsSequence",
            EPasswordPolicyError.IsExpired => "IsExpired",
            EPasswordPolicyError.IsNew => "IsNew",
            EPasswordPolicyError.IsRepetition => "IsRepetition",
            EPasswordPolicyError.IsEmpty => "IsEmpty",
            EPasswordPolicyError.AlphaNumeric => "AlphaNumeric",
            EPasswordPolicyError.NotEnoughAlpha => "NotEnoughAlpha",
            EPasswordPolicyError.RegexFailed => "RegexFailed",
            EPasswordPolicyError.ConfirmationFailed => "ConfirmationFailed",
            EPasswordPolicyError.UnsuportedCharacter => "UnsuportedCharacter",
            EPasswordPolicyError.SpecialNotAllowed => "SpecialNotAllowed",
            _ => "Password field is invalid",
        };
    }
}
