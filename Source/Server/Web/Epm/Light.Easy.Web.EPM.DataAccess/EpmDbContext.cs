namespace Light.Easy.Web.EPM.DataAccess
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using System;

    public class EpmDbContext : SqlServerDbContext
    {
        public static string DefaultSchema = "epm";
        private readonly string connectionString;
        private readonly string connectionStringMongoDb;

        public EpmDbContext()
        {
        }

        public EpmDbContext(IConfiguration configuration)
        {
            this.connectionString = configuration.GetConnectionString(typeof(EpmDbContext).Name);
            this.connectionStringMongoDb = configuration.GetValue<string>("Easy:Global:Bus:Repository:Url");
        }

        public override string MigrationsAssembly => "Light.Easy.Migrations.Epm";

        public override string ConnectionString => this.connectionString;

        public override string ConnectionStringMongoDb => this.connectionStringMongoDb;

        public DbSet<Brand> Brand { get; set; }

        public DbSet<Hardware> Hardware { get; set; }

        public DbSet<Option> Option { get; set; }

        public DbSet<OptionExclude> OptionExcluse { get; set; }

        public DbSet<OptionAction> OptionAction { get; set; }

        public DbSet<OptionRule> OptionRule { get; set; }

        public DbSet<OptionMap> OptionMap { get; set; }

        public DbSet<OsfPropertyMap> OsfPropertyMaps { get; set; }

        public DbSet<ProductProperty> ProductProperty { get; set; }

        public DbSet<OptionProperty> OptionProperty { get; set; }

        public DbSet<HardwareProperty> HardwareProperty { get; set; }

        public DbSet<PropertyType> PropertyType { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<ProductFamily> ProductFamily { get; set; }

        public DbSet<OptionFamily> OptionFamily { get; set; }

        public DbSet<ProductCategory> ProductCategory { get; set; }

        public DbSet<ProductHardware> ProductHardware { get; set; }

        public DbSet<OptionGroup> OptionGroup { get; set; }

        public DbSet<OptionOptionGroup> OptionOptionGroup { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(EpmDbContext).Assembly);

            // modelBuilder.Entity<OsfPropertyMap>()
            //    .Property(x => x.Id)
            //    .ValueGeneratedOnAdd();

            // modelBuilder.Entity<OptionExclude>()
            //    .HasKey(x => new { x.OptionId, x.ExcludeId });

            // modelBuilder.Entity<OptionExclude>()
            //    .HasOne(x => x.Option)
            //    .WithMany(x => x.ExcludesOptions)
            //    .HasForeignKey(x => x.OptionId);

            // modelBuilder.Entity<OptionExclude>()
            //    .HasOne(x => x.Exclude)
            //    .WithMany(x => x.ExcludedByOptions)
            //    .HasForeignKey(x => x.ExcludeId);

            // modelBuilder.Entity<Option>()
            //    .HasMany(x => x.ExcludesOptions);

            // modelBuilder.Entity<Product>()
            //    .HasMany(x => x.ProductHardware);

            // modelBuilder.Entity<Product>()
            //    .HasMany(x => x.Properties);

            // modelBuilder.Entity<Hardware>()
            //    .HasOne(x => x.Brand)
            //    .WithMany(x => x.Hardware)
            //    .HasForeignKey(x => x.BrandId);

            // modelBuilder.Entity<Product>()
            //    .HasOne(x => x.Brand)
            //    .WithMany(x => x.Products)
            //    .HasForeignKey(x => x.BrandId);

            // modelBuilder.Entity<Product>()
            //    .HasOne(x => x.Family)
            //    .WithMany(x => x.Products)
            //    .HasForeignKey(x => x.FamilyId);

            // modelBuilder.Entity<Option>()
            //    .HasOne(x => x.Brand)
            //    .WithMany(x => x.Options)
            //    .HasForeignKey(x => x.BrandId);

            // modelBuilder.Entity<ProductHardware>()
            //    .HasMany(x => x.OptionMaps);

            // modelBuilder.Entity<ProductProperty>()
            //    .HasOne(x => x.Product)
            //    .WithMany(x => x.Properties)
            //    .HasForeignKey(x => x.ProductId);

            // modelBuilder.Entity<ProductProperty>()
            //    .HasOne(x => x.Product);

            // modelBuilder.Entity<ProductProperty>()
            //    .HasOne(x => x.Property);
        }
    }
}
