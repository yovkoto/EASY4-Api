namespace Light.Easy.Web.Am.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;

    public class AmDbContext : SqlServerDbContext
    {
        public static string DefaultSchema = "am";
        private readonly string connectionString;

        public AmDbContext()
        {
        }

        public AmDbContext(IConfiguration configuration)
            : base(configuration)
        {
            this.connectionString = configuration.GetConnectionString(typeof(AmDbContext).Name);
        }

        public override string MigrationsAssembly => "Light.Easy.Migrations.Am";

        public override string ConnectionString => this.connectionString;

        public DbSet<Account> Account { get; set; }

        public DbSet<AccountProperties> AccountProperties { get; set; }

        public DbSet<AccountBookingPackage> AccountBookingPackage { get; set; }

        public DbSet<AccountBookingPackageType> AccountBookingPackageType { get; set; }

        public DbSet<UserPositionType> UserPositionType { get; set; }

        public DbSet<UserStatusType> UserStatusType { get; set; }

        public DbSet<TanType> TanType { get; set; }

        public DbSet<User> User { get; set; }

        public DbSet<UserTan> UserTan { get; set; }

        public DbSet<Role> Role { get; set; }

        public DbSet<PortalAccessRules> PortalAccessRules { get; set; }

        public DbSet<PortalAccessRoles> PortalAccessRoles { get; set; }

        public DbSet<Membership> Membership { get; set; }

        public DbSet<SalutationType> SalutationType { get; set; }

        public DbSet<UserType> UserType { get; set; }

        public DbSet<AccountFilterType> AccountFilterType { get; set; }

        public DbSet<UserAccountFilter> UserAccountFilter { get; set; }

        public DbSet<AccountStatusType> AccountStatusType { get; set; }

        public DbSet<AccountRegionType> AccountRegionType { get; set; }

        public DbSet<UserPasswordHistory> UserPasswordHistory { get; set; }

        public DbSet<VodafoneController> VodafoneController { get; set; }

        public DbSet<VAccountBooking> VAccountBooking { get; set; }

        public DbSet<ApplicationType> ApplicationTypes { get; set; }

        public DbSet<AccessToken> AccessTokens { get; set; }

        public DbSet<AccessIp> AccessIps { get; set; }

        public DbSet<UserSubstitution> UserSubstitution { get; set; }

        public DbSet<Group> Groups { get; set; }

        public DbSet<GroupMembership> GroupMemberships { get; set; }

        public DbSet<Message> Messages { get; set; }

        public DbSet<MessageStatus> MessageStatuses { get; set; }

        public DbSet<ELearning> Elearning { get; set; }

        public DbSet<ElearningImportHistory> ElearningImportHistory { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AmDbContext).Assembly);
            /*
            modelBuilder.Entity<ApplicationType>()
                .HasData(new ApplicationType
                {
                    Id = Guid.NewGuid(),
                    Name = Constants.ApplicationTypes.ContractManager,
                    Key = Constants.ApplicationTypes.Keys[Constants.ApplicationTypes.ContractManager],
                });
            */

            modelBuilder.Entity<User>()
                .HasMany(u => u.UserSubstitutionSources)
                .WithOne(s => s.Source)
                .HasForeignKey(s => s.SourceId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<User>()
                .HasMany(u => u.UserSubstitutionTargets)
                .WithOne(s => s.Target)
                .HasForeignKey(s => s.TargetId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
