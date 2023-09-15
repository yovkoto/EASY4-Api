namespace Light.Easy.Tests.Am
{
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.BusinessLogic;
    using Light.Easy.Web.Am.DataAccess;
    using Moq;
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Xunit;

    [Collection("Database collection")]

    public class AccountServiceTests
    {
        private readonly AccountService accountService;
        private DatabaseFixture fixture;
        public AccountServiceTests(DatabaseFixture fixture)
        {
            this.fixture = fixture;

            var accountRepo = new AccountRepository(this.fixture.DbContext, null);
            var accountPropRepoMock = new Mock<IAccountPropertiesRepository>();
            var accountEposRepoMock = new Mock<IAccountEposRepository>();

            this.accountService = new AccountService(accountRepo, accountPropRepoMock.Object, accountEposRepoMock.Object, fixture.DbContext);
        }

        [Fact]
        public async Task GetAccountByKey_NullKey_ThrowsException()
        {
            // Assert
            await Assert.ThrowsAsync<EasyException>(() => this.accountService.GetByKey(null));
        }

        [Fact]
        public async Task GetAccountByKey_AccountsExists_ReturnsAccount()
        {
            // Act
            var account = await this.accountService.GetByKey("11110142");
            // Assert
            Assert.NotNull(account);
            Assert.Equal("John Doee", account.Name);
        }

        [Fact]
        public async Task Account_Exists_ReturnsTrue()
        {
            // Act
            var accountExists = await this.accountService.Exists("11110142");

            // Assert
            Assert.True(accountExists);
        }

        [Fact]
        public async Task RemoveAccountByKey_ShouldRemoveSuccessfully()
        {
            // Act
            var account = await this.accountService.GetByKey("99999999");
            await this.accountService.RemoveByKey(account.Id);
            var accountExistsAfterRemoval = await accountService.Exists("99999999");

            // Assert
            Assert.False(accountExistsAfterRemoval);

            // Restore
            await this.accountService.Add(account);
        }

        [Fact]
        public async Task RemoveAccountByKey_NullKey_ThrowsException()
        {
            // Assert
            await Assert.ThrowsAsync<EasyException>(() => this.accountService.RemoveByKey(null));
        }

        [Fact]
        public async Task RemoveAccountByKey_NotExistingKey_ThrowsException()
        {
            // Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => this.accountService.RemoveByKey("123123"));
        }

        [Fact]
        public async Task UpdateAccount_NotExistingVoid_ThrowsException()
        {
            var account = await accountService.GetByKey("11110142");

            // Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => this.accountService.Update(account));
        }

        [Fact]
        public async Task GetAccountByControllerId_AccountExists_ReturnsAccount()
        {
            // Act
            var account = await this.accountService.GetByKey("99999999");

            var getAccountByControllerId = await this.accountService.GetByControllerId(account.ControllerId);

            // Assert
            Assert.NotNull(getAccountByControllerId);

            // Additionally, you can check if the returned result contains an account with the expected ControllerId
            Assert.Contains(getAccountByControllerId, a => a.ControllerId == account.ControllerId);
        }

        [Fact]
        public async Task Account_ExistsByAccountIdAndControllerId_ReturnsTrue()
        {
            // Act
            var account = await this.accountService.GetByKey("11110142");
            var accountExists = await this.accountService.Exists(account.Id, account.ControllerId);

            // Assert
            Assert.True(accountExists);
        }
    }
}
