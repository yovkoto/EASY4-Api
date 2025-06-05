namespace Light.Easy.Booking.DataAccess
{
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;

    public class BookingDbContext : SqlServerDbContext
    {
        private readonly string connectionString;

        public BookingDbContext(IConfiguration configuration)
            : base(configuration)
        {
            this.connectionString = configuration.GetConnectionString(typeof(BookingDbContext).Name);
        }

        public override string MigrationsAssembly => "Light.Easy.Migrations.Booking";

        public static string DefaultSchema { get; set; } = Essential.Key;

        public override string ConnectionString => this.connectionString;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        public DbSet<Process> Process { get; set; }

        public DbSet<Payment> Payment { get; set; }

        public DbSet<Identification> Identification { get; set; }

        public DbSet<Consent> Consent { get; set; }

        public DbSet<Evn> Evn { get; set; }

        public DbSet<Order> Order { get; set; }

        public DbSet<Step> Step { get; set; }

        public DbSet<Document> Document { get; set; }

        public DbSet<InstallationSite> InstallationSite { get; set; }

        public DbSet<DeliverySite> DeliverySite { get; set; }

        public DbSet<Customer> Customer { get; set; }

        public DbSet<Booking.Domain.Product> Product { get; set; }

        public DbSet<BookedProduct> BookedProduct { get; set; }

        public DbSet<BookableProduct> BookableProduct { get; set; }

        public DbSet<BookableCondition> BookableCondition { get; set; }

        public DbSet<HardwareContract> HardwareContract { get; set; }

        public DbSet<DigitalSignArchive> DigitalSignArchive { get; set; }

        public DbSet<Hardware> Hardware { get; set; }

        public DbSet<Contract> Contract { get; set; }

        public DbSet<Option> Options { get; set; }

        public DbSet<ContractCancellation> ContractCancellation { get; set; }

        public DbSet<ActivationType> ActivationType { get; set; }

        public DbSet<BusinessCase> BusinessCase { get; set; }

        public DbSet<PortationType> PortationType { get; set; }

        public DbSet<OrderHistory> OrderHistory { get; set; }

        public DbSet<DigitalSignArchive> DigitalSignArchives { get; set; }

        public DbSet<OrderStateCable> OrderStateCables { get; set; }

        public DbSet<DigitalSignSkipReason> DigitalSignSkipReasons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(BookingDbContext).Assembly);
        }

        public virtual void Modify(object entity, EntityState targetState = EntityState.Modified)
        {
            var e = entity as IDirty;

            System.Diagnostics.Trace.WriteLine($"Modify: {entity.GetType().Name} / {targetState}");

            if (e.Dirty != Easy.Domain.Common.Enums.EDirty.undefined)
            {
                return;
            }

            this.Attach(entity).State = targetState;
        }
    }
}
