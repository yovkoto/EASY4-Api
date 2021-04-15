namespace Light.Easy.Web.EPM.DataAccess
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;

    public class EpmDbContext : SqlServerDbContext
    {
        public static string DefaultSchema = "epm";
        private readonly string connectionString;

        public EpmDbContext(IConfiguration configuration)
        {
            this.connectionString = configuration.GetConnectionString(typeof(EpmDbContext).Name);
        }

        public override string ConnectionString
        {
            get
            {
                return this.connectionString;
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(EpmDbContext).Assembly);

            //modelBuilder.Entity<Brand>().HasMany(x => x.products).WithOne();
            //modelBuilder.Entity<Brand>().HasMany(x => x.options).WithOne();
            //modelBuilder.Entity<Brand>().HasMany(x => x.hardware).WithOne();

            modelBuilder.Entity<OptionExclude>()
                .HasKey(x => new { x.optionId, x.excludeId });

            modelBuilder.Entity<OptionExclude>()
                .HasOne(x => x.option)
                .WithMany(x => x.excludesOptions)
                .HasForeignKey(x => x.optionId);

            modelBuilder.Entity<OptionExclude>()
                .HasOne(x => x.exclude)
                .WithMany(x => x.excludedByOptions)
                .HasForeignKey(x => x.excludeId);

            modelBuilder.Entity<Option>()
                .HasMany(x => x.excludesOptions);

            modelBuilder.Entity<Product>()
                .HasMany(x => x.productHardware);

            modelBuilder.Entity<Product>()
                .HasMany(x => x.properties);

            modelBuilder.Entity<Hardware>()
                .HasOne(x => x.brand)
                .WithMany(x => x.hardware)
                .HasForeignKey(x => x.brandId);

            modelBuilder.Entity<Product>()
                .HasOne(x => x.brand)
                .WithMany(x => x.products)
                .HasForeignKey(x => x.brandId);

            modelBuilder.Entity<Product>()
                .HasOne(x => x.family)
                .WithMany(x => x.products)
                .HasForeignKey(x => x.familyId);

            modelBuilder.Entity<Option>()
                .HasOne(x => x.brand)
                .WithMany(x => x.options)
                .HasForeignKey(x => x.brandId);

            modelBuilder.Entity<ProductHardware>()
                .HasMany(x => x.optionMaps);

            modelBuilder.Entity<ProductProperty>()
                .HasOne(x => x.product)
                .WithMany(x => x.properties)
                .HasForeignKey(x => x.productId);

            modelBuilder.Entity<ProductProperty>()
                .HasOne(x => x.product);

            modelBuilder.Entity<ProductProperty>()
                .HasOne(x => x.property);
        }
    }
}
