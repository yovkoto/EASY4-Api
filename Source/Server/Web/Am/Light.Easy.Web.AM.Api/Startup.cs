namespace Light.Easy.Web.AM.Api
{
    using System.Reflection;
    using Light.Easy.Cache.BusinessLogic;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Web;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.Am.BusinessLogic;
    using Light.Easy.Web.AM.BusinessLogic;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.AM.DataAccess;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env)
            : base(configuration, env)
        {
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }

        public void ConfigureServices(IServiceCollection services)
        {
            this.ConfigureServicesBase(services);

            services
                .AddSqlServerDb<AmDbContext, AmDbContext>()
                .AddAutoMapperProfile(typeof(IDeletableEntity).GetTypeInfo().Assembly)
                .AddScoped<IAccountService, AccountService>()
                .AddScoped<IAccountRepository, AccountRepository>()
                .AddScoped<IUserService, UserService>()
                .AddScoped<IUserRepository, UserRepository>()
                .AddScoped<IVodafoneService, VodafoneService>()
                .AddScoped<IVodafoneRepository, VodafoneRepository>()
                .AddScoped<IUserTanService, UserTanService>()
                .AddScoped<IUserTanRepository, UserTanRepository>()
                .AddScoped<ISessionRepository, SessionRepository>()
                .AddScoped<ISessionService, SessionService>()
                .AddScoped<IRoleRepository, RoleRepository>()
                .AddScoped<IAccountPropertiesRepository, AccountPropertiesRepository>()
                .AddScoped<IAccountEposRepository, AccountEposRepository>()
                .AddScoped<IMembershipRepository, MembershipRepository>()
                .AddScoped<IAccessTokenRepository, AccessTokenRepository>()
                .AddScoped<IAccessTokenService, AccessTokenService>()
                .AddScoped<IAccessIpRepository, AccessIpRepository>()
                .AddScoped<IAccessIpService, AccessIpService>()
                .AddScoped<IUserSubstitutionRepository, UserSubstitutionRepository>()
                .AddScoped<IUserSubstitutionService, UserSubstitutionService>()
                .AddScoped<IPortalAccessRulesRepository, PortalAccessRulesRepository>()
                .AddScoped<IPortalAccessRulesService, PortalAccessRulesService>()
                .AddScoped<IPortalAccessRoleRepository, PortalAccessRoleRepository>()
                .AddScoped<IPortalAccessRoleService, PortalAccessRoleService>()
                .AddScoped<IAccessService, AccessService>()
                .AddScoped<IApplicationTypeRepository, ApplicationTypeRepository>()
                .AddScoped<IGroupRepository, GroupRepository>()
                .AddScoped<IGroupService, GroupService>()
                .AddScoped<IMessageRepository, MessageRepository>()
                .AddScoped<IMessageService, MessageService>()
                .AddScoped<IGroupMembershipRepository, GroupMembershipRepository>()
                .AddScoped<IGroupMembershipService, GroupMembershipService>()
                .AddScoped<IMessageStatusRepository, MessageStatusRepository>()
                .AddScoped<IMessageStatusService, MessageStatusService>()
                .AddScoped<IDealerCache, DealerCache>()
                .AddScoped<IGroupMembershipService, GroupMembershipService>()
                .AddScoped<IElearningService, ElearningService>()
                .AddScoped<IELearningRepository, ELearningRepository>();
        }
    }
}
