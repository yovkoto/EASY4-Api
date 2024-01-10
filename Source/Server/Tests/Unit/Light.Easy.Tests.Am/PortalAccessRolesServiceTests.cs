/* kp commented by aymen and nils request 21.11.2023 => we dont have redis / bus / connections to other services also we need to write unit tests
namespace Light.Easy.Tests.Am
{
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.BusinessLogic;
    using Light.Easy.Web.AM.DataAccess;
    using Light.Easy.Web.AM.Domain;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Xunit;

    [Collection("Database collection")]

    public class PortalAccessRolesServiceTests
    {
        private readonly IPortalAccessRoleService portalAccessRoleService;
        private readonly TestAmDbContext amDbContext;

        public PortalAccessRolesServiceTests()
        {
            this.amDbContext = new TestAmDbContext();

            var portalRolesRepoMock = new PortalAccessRoleRepository(this.amDbContext);

            this.portalAccessRoleService = new PortalAccessRoleService(portalRolesRepoMock);
        }

        [Fact]
        public async Task AddPortalAccessRoles()
        {
            var rule = new PortalAccessRoles { Id = 1 };

            await this.portalAccessRoleService.Add(rule);

            Assert.NotNull(await this.amDbContext.PortalAccessRoles.FindAsync(rule.Id));
        }

        [Fact]
        public async Task GetPortalAccessRoles()
        {
            var rule = new PortalAccessRoles { Id = 2 };

            await this.portalAccessRoleService.Add(rule);

            Assert.IsAssignableFrom<IEnumerable<PortalAccessRoles>>(await this.portalAccessRoleService.Get());
        }
    }
}
*/