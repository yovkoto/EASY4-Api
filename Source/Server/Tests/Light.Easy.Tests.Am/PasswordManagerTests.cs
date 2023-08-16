namespace Light.Easy.Tests.Am
{
    using Light.Easy.Web.AM.BusinessLogic;
    using System;
    using Xunit;

    public class PasswordManagerTests
    {
        [Fact]
        public void CreateHash_ValidPassword()
        {
            string password = Guid.NewGuid().ToString();
            string hash = PasswordManager.CreateHash(password, "sha512");
            Assert.True(PasswordManager.ValidatePassword(password, hash));
        }

        [Fact]
        public void CreateHash_InvalidPassword()
        {
            string password = Guid.NewGuid().ToString();
            string hash = PasswordManager.CreateHash(password, "sha512");
            Assert.False(PasswordManager.ValidatePassword(password + " ", hash));
        }

        [Fact]
        public void CreateHash_ThrowsInvalidAlgoName()
        {
            string password = Guid.NewGuid().ToString();
            Assert.Throws<System.Security.Cryptography.CryptographicException>(() => PasswordManager.CreateHash(password + " ", "sha532"));
        }

    }
}
