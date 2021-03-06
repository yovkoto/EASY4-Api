namespace Light.Easy.Store.DataAccess
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;

    public class StoreDbContext : SqlServerDbContext
    {
        private readonly string connectionString;

        public StoreDbContext(IConfiguration configuration) : base()
        {

            this.connectionString = configuration.GetConnectionString("epm");
        }

        public override string ConnectionString
        {
            get
            {
                return this.connectionString;
            }
        }

        public DbSet<Product> Products { get; set; }

        public DbSet<Hardware> Hardwares { get; set; }

        public DbSet<ProductHardware> ProductHardwareMaps { get; set; }

        public DbSet<Option> Services { get; set; }

        public DbSet<OptionMap> ServiceMaps { get; set; }

        public DbSet<OptionExclude> ServiceExcludes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(StoreDbContext).Assembly);

            //modelBuilder.Entity<Brand>().HasMany(x => x.products).WithOne();
            //modelBuilder.Entity<Brand>().HasMany(x => x.options).WithOne();
            //modelBuilder.Entity<Brand>().HasMany(x => x.hardware).WithOne();

            modelBuilder.Entity<OptionExclude>()
                .HasKey(x => new { x.OptionId, x.ExcludeId });

            modelBuilder.Entity<OptionExclude>()
                .HasOne(x => x.Option)
                .WithMany(x => x.ExcludesOptions)
                .HasForeignKey(x => x.OptionId);

            modelBuilder.Entity<OptionExclude>()
                .HasOne(x => x.Exclude)
                .WithMany(x => x.ExcludedByOptions)
                .HasForeignKey(x => x.ExcludeId);

            modelBuilder.Entity<Option>()
                .HasMany(x => x.ExcludesOptions);

            modelBuilder.Entity<Product>()
                .HasMany(x => x.ProductHardware);

            modelBuilder.Entity<Hardware>()
                .HasOne(x => x.Brand)
                .WithMany(x => x.Hardware)
                .HasForeignKey(x => x.BrandId);

            modelBuilder.Entity<Product>()
                .HasOne(x => x.Brand)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.BrandId);

            modelBuilder.Entity<Option>()
                .HasOne(x => x.Brand)
                .WithMany(x => x.Options)
                .HasForeignKey(x => x.BrandId);

            modelBuilder.Entity<ProductHardware>()
                .HasMany(x => x.OptionMaps);
        }
    }
}
