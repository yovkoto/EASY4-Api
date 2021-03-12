using Light.Easy.Booking.Domain;
using Light.Easy.Domain.DataAccess;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Light.Easy.Domain.Data;
using Light.Easy.Domain.Data.Context;

namespace Light.Easy.Web.Log.DataAccess
{
    public class BookingDbContext : EasyDbContext
    {
        public BookingDbContext(IConfiguration configuration) : base(configuration, "booking")
        {
        }

        public override string ConnectionString
        {
            get
            {
                return this.connectionString;
            }
        }

        public DbSet<Process> processes { get; set; }

        public DbSet<Order> orders { get; set; }

        public DbSet<Step> steps { get; set; }

        public DbSet<Document> documents { get; set; }

        public DbSet<Customer> customers { get; set; }

        public DbSet<Booking.Domain.Product> products { get; set; }

        public DbSet<Booking.Domain.Option> options { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(BookingDbContext).Assembly);

            modelBuilder.Entity<Process>()
                .HasKey(x => x.id);

            modelBuilder.Entity<Process>()
                .Property(x => x.id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Process>()
                .HasOne(x => x.customer)
                .WithOne(x => x.process)
                .HasForeignKey<Customer>(x => x.processId);

            modelBuilder.Entity<Process>()
                .HasMany(x => x.orders);

            modelBuilder.Entity<Customer>()
                .HasKey(x => x.id);

            modelBuilder.Entity<Customer>()
                .Property(x => x.id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Order>()
                .HasKey(x => x.id);

            modelBuilder.Entity<Order>()
                .Property(x => x.id)
                .ValueGeneratedOnAdd();


            //modelBuilder.Entity<Order>()
            //    .HasOne(x => x.deliverySite)
            //    .WithOne(x => x.order)
            //    .HasForeignKey<DeliverySite>(x => x.orderId);

            //modelBuilder.Entity<Order>()
            //    .HasOne(x => x.installationSite)
            //    .WithOne(x => x.order)
            //    .HasForeignKey<InstallationSite>(x => x.orderId);

            modelBuilder.Entity<InstallationSite>()
                .HasOne(x => x.order)
                .WithOne(x => x.installationSite)
                .HasForeignKey<InstallationSite>(x=>x.orderId);

            modelBuilder.Entity<InstallationSite>()
                .Property(x => x.id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Mnp>()
                .HasOne(x => x.order)
                .WithOne(x=>x.mnp)
                .HasForeignKey<Mnp>(x => x.orderId);

            modelBuilder.Entity<Mnp>()
                .Property(x => x.id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Order>()
                .HasMany(x => x.products);

            modelBuilder.Entity<Booking.Domain.Product>()
                .Property(x => x.id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Booking.Domain.Option>()
                .HasOne(x => x.product)
                .WithMany(x => x.options)
                .HasForeignKey(x=>x.productId);

            modelBuilder.Entity<Booking.Domain.Option>()
                .Property(x => x.id)
                .ValueGeneratedOnAdd();
        }
    }
}
