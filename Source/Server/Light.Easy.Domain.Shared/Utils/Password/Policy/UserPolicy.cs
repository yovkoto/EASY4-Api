namespace Light.Easy.Domain.Shared.Utils.Password.Policy
{
    using System.Collections.Generic;

    public class UserPolicy : PasswordPolicy
    {
        public UserPolicy()
        {
            this.MinLower = 1;
            this.MinUpper = 1;
            this.MinSpecial = 1;
            this.MinLength = 8;
            this.MaxLength = 16;
            this.SpecialAllowed = false;
            this.ForbiddenCharacters = new List<char> { ',', '&', ';' };
        }
    }
}
