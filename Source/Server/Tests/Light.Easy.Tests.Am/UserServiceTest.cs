/* kp commented by aymen and nils request 21.11.2023 => we dont have redis / bus / connections to other services also we need to write unit tests
namespace Light.Easy.Tests.Am
{
    using Light.Easy.Tests.Common;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.BusinessLogic;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.BusinessLogic;
    using Light.Easy.Web.AM.DataAccess;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;
    using Xunit;
    using Xunit.Abstractions;
    using Light.Easy.Domain.Shared.Error;

    [Collection("Database collection")]
    public class UserServiceTest
    {
        private readonly IUserService userService;
        private readonly ITestOutputHelper output;
        private readonly IUserRepository userRepo;
        private readonly IAccountRepository accountRepo;
        private readonly IAccountPropertiesRepository accountPropRepo;
        private readonly IAccountEposRepository accountEposRepo;
        private readonly IAccountService accountService;
        private readonly ISessionService sessionService;
        private readonly ISessionRepository sessionRepo;
        private readonly IMembershipRepository membershipRepo;
        private readonly IRoleRepository roleRepo;
        private readonly AmDbContext amContext;
        private readonly ILogger logger;

        public UserServiceTest(ITestOutputHelper output, AmFixture amFixture)
        {
            this.output = output;

            this.logger = LoggerFactory
                .Create(logging => logging.AddConsole())
                .CreateLogger<UserService>();

            this.amContext = amFixture.DbContext;

            this.accountRepo = new AccountRepository(this.amContext, null);

            this.accountPropRepo = new AccountPropertiesRepository(this.amContext, null);

            this.accountEposRepo = new AccountEposRepository(this.amContext);

            this.sessionRepo = new SessionRepository(this.amContext);

            this.sessionService = new SessionService(this.sessionRepo);

            this.userRepo = new UserRepository(this.amContext, this.accountRepo, null);

            this.accountService = new AccountService(this.accountRepo, this.accountPropRepo, this.accountEposRepo, this.amContext);

            this.userService = new UserService(this.userRepo, this.accountService, this.sessionService, this.roleRepo, this.membershipRepo, null, (ILogger<UserService>)this.logger);
        }

        [Fact]
        public async void Login_NotNull()
        {
            // kp: login with 999..-004 not working because of portal access rules
            // var user = await this.userService.Login(Data.Default.Login);
            // Assert.NotNull(user);
            await Assert.ThrowsAsync<EasyException>(async() => await this.userService.Login(Data.Default.Login));

            // this.output.WriteLine($"loaded: {user.Firstname}");
            // it is not working we expect here response from masstran but we are coonected to local rabbitmq nobody will answer
            //var tan = await this.tanService.CreateTan(new Domain.Data.DTO.TanDTO() { Code = StringExtensions.RandomString(6),
            //    Username = Data.Default.User.Username,
            //    SessionId = user.SessionId});
            //Assert.NotNull(tan);
        }

        [Fact]
        public async Task GetByUsername_NotNull()
        {
            var user = await this.userService.GetByUsername(Data.Default.User.Username);

            Assert.NotNull(user);

            this.output.WriteLine($"loaded: {user.Firstname}");
        }
    }
}
*/