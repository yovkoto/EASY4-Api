using Light.Easy.Core.DataAccess;
using Light.Easy.Store.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Light.Easy.Store.DataAccess
{
    public class StoreDbContext : SqlServerDbContext
    {
        private readonly string connectionString;

        public StoreDbContext(IConfiguration configuration) : base()
        {
            
            this.connectionString = configuration.GetConnectionString("raw");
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
                .HasKey(x => new { x.optionId, x.excludeId });

            modelBuilder.Entity<OptionExclude>()
                .HasOne(x => x.option)
                .WithMany(x => x.ExcludesOptions)
                .HasForeignKey(x => x.optionId);

            modelBuilder.Entity<OptionExclude>()
                .HasOne(x => x.exclude)
                .WithMany(x => x.ExcludedByOptions)
                .HasForeignKey(x => x.excludeId);

            modelBuilder.Entity<Option>()
                .HasMany(x=>x.ExcludesOptions);

            modelBuilder.Entity<Product>()
                .HasMany(x => x.productHardware);

            modelBuilder.Entity<Hardware>()
                .HasOne(x => x.brand)
                .WithMany(x => x.hardware)
                .HasForeignKey(x=>x.brandId);

            modelBuilder.Entity<Product>()
                .HasOne(x => x.brand)
                .WithMany(x => x.products)
                .HasForeignKey(x => x.brandId);

            modelBuilder.Entity<Option>()
                .HasOne(x => x.Brand)
                .WithMany(x => x.options)
                .HasForeignKey(x => x.BrandId);

            modelBuilder.Entity<ProductHardware>()
                .HasMany(x=>x.optionMaps);
        }
    }
}
