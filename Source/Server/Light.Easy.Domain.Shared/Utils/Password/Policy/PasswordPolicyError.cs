namespace Light.Easy.Domain.Shared.Utils.Password.Policy
{
    public enum PasswordPolicyError
    {
        None = 0,
        TooShort = 1,
        TooLong = 2,
        NotEnoughUpperCase = 4,
        NotEnoughLowerCase = 8,
        NotEnoughDigits = 16,
        NotEnoughSpecial = 32,
        IsSequence = 64,
        IsExpired = 128,
        IsNew = 256,
        IsRepetition = 512,
        IsEmpty = 1024,
        AlphaNumeric = 2048,
        NotEnoughAlpha = 4096,
        RegexFailed = 8192,
        ConfirmationFailed = 16384,
        UnsuportedCharacter = 32768,
        SpecialNotAllowed = 65536
    }
}
