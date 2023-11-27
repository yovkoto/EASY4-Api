/* kp commented by aymen and nils request 21.11.2023 => we dont have redis / bus / connections to other services also we need to write unit tests
namespace Light.Easy.Tests.Am
{
    using Light.Easy.Web.Am.BusinessLogic;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.AM.BusinessLogic;
    using Light.Easy.Web.AM.DataAccess;
    using Microsoft.Extensions.Logging;
    using Xunit;

    [Collection("Database collection")]
    public class UserTanServiceTests
    {
        private readonly UserTanService userTanService;
        private readonly AmFixture fixture;
        public UserTanServiceTests(AmFixture fixture)
        {
            this.fixture = fixture;

            var accountRepository = new AccountRepository(fixture.DbContext, null);
            var userRepository = new UserRepository(fixture.DbContext, accountRepository, null);
            var userTanRepository = new UserTanRepository(this.fixture.DbContext);
            var accountPropsRepo = new AccountPropertiesRepository(fixture.DbContext, null);
            var accountEposRepo = new AccountEposRepository(fixture.DbContext);
            var sessRepo = new SessionRepository(fixture.DbContext);
            var rolesRepo = new RoleRepository(fixture.DbContext);
            var membershipRepo = new MembershipRepository(fixture.DbContext);

            var accountService = new AccountService(accountRepository, accountPropsRepo, accountEposRepo, fixture.DbContext);
            var sessionService = new SessionService(sessRepo);

            var logger = LoggerFactory
                .Create(logging => logging.AddConsole())
                .CreateLogger<UserService>();
            
            var userService = new UserService(userRepository, accountService, sessionService, rolesRepo, membershipRepo, fixture.Bus, logger);

            this.userTanService = new UserTanService(userTanRepository, userService, fixture.Bus);
        }

        [Fact]
        public async void CreateTan_NotNull()
        {
            // Act
            var tan = await this.userTanService.CreateTan(new Domain.Data.DTO.TanDTO() 
            {
                Username = "99999999-004"
            });

            // Assert
            Assert.NotNull(tan);
            Assert.NotNull(tan.Code);
        }
    }
}
*/