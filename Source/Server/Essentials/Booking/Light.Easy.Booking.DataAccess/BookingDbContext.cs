namespace Light.Easy.Booking.DataAccess
{
    using Light.Easy.Booking.Domain;
    using Microsoft.Extensions.Configuration;
    using Microsoft.EntityFrameworkCore;
    using Light.Easy.Domain.DataAccess;

    public class BookingDbContext : SqlServerDbContext
    {
        private readonly string connectionString;

        public BookingDbContext(IConfiguration configuration)
        {
            this.connectionString = configuration.GetConnectionString(typeof(BookingDbContext).Name);
        }

        public override string ConnectionString
        {
            get
            {
                return this.connectionString;
            }
        }

        public DbSet<Process> Processes { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<Step> Steps { get; set; }

        public DbSet<Document> Documents { get; set; }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Booking.Domain.Product> Products { get; set; }

        public DbSet<Booking.Domain.Option> Options { get; set; }

        public DbSet<ContractCancellation> ContractCancellation { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(BookingDbContext).Assembly);

            modelBuilder.Entity<Process>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<Process>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Process>()
                .HasOne(x => x.Customer)
                .WithOne(x => x.Process)
                .HasForeignKey<Customer>(x => x.ProcessId);

            modelBuilder.Entity<Process>()
                .HasMany(x => x.Orders);

            modelBuilder.Entity<Customer>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<Customer>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Customer>()
                .HasMany(x => x.Contracts)
                .WithOne(x => x.Customer);

            modelBuilder.Entity<Payment>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Payment>()
                .HasOne(x => x.Customer)
                .WithOne(x => x.Payment)
                .HasForeignKey<Payment>(x => x.CustomerId);

            modelBuilder.Entity<Contract>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Order>()
                .HasOne(x => x.Contract)
                .WithOne(x => x.Order)
                .HasForeignKey<Contract>(x => x.OrderId);

            modelBuilder.Entity<Contract>()
                .HasMany(x => x.BookableProducts)
                .WithOne(x => x.Contract)
                .HasForeignKey(x => x.ContractId);

            modelBuilder.Entity<Contract>()
                .HasOne(x => x.BookedProduct)
                .WithOne(x => x.Contract)
                .HasForeignKey<BookedProduct>(x => x.ContractId);

            modelBuilder.Entity<Contract>()
                .HasOne(x => x.ContractCancellation)
                .WithOne(x => x.Contract)
                .HasForeignKey<ContractCancellation>(x => x.ContractId);

            modelBuilder.Entity<ContractCancellation>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            // modelBuilder.Entity<ContractCancellation>()
            //     .HasOne(x => x.contract)
            //     .WithOne(x => x.contractCancellation)
            //     .HasForeignKey<Contract>(x => x.contractId);

            modelBuilder.Entity<BookableProduct>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<BookedProduct>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<HardwareContract>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<HardwareContract>()
                .HasOne(x => x.Product)
                .WithMany(x => x.HardwareContracts)
                .HasForeignKey(x => x.ProductId);

            modelBuilder.Entity<BookableCondition>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<BookableCondition>()
                .HasOne(x => x.Product)
                .WithMany(x => x.Conditions)
                .HasForeignKey(x => x.ProductId);

            modelBuilder.Entity<Booking.Domain.Hardware>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Booking.Domain.Hardware>()
                .HasOne(x => x.Product)
                .WithMany(x => x.BookableHardware)
                .HasForeignKey(x => x.ProductId);

            modelBuilder.Entity<Order>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<Order>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Order>()
                .HasMany(x => x.Products);

            modelBuilder.Entity<Order>()
                .HasMany(x => x.Steps);

            modelBuilder.Entity<Order>()
                .HasMany(x => x.Documents);

            modelBuilder.Entity<Document>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<Document>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<DeliverySite>()
                .HasOne(x => x.Order)
                .WithOne(x => x.DeliverySite)
                .HasForeignKey<DeliverySite>(x => x.OrderId);

            modelBuilder.Entity<DeliverySite>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<InstallationSite>()
                .HasOne(x => x.Order)
                .WithOne(x => x.InstallationSite)
                .HasForeignKey<InstallationSite>(x => x.OrderId);

            modelBuilder.Entity<InstallationSite>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Mnp>()
                .HasOne(x => x.Order)
                .WithOne(x => x.Mnp)
                .HasForeignKey<Mnp>(x => x.OrderId);

            modelBuilder.Entity<Mnp>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Booking.Domain.Product>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Booking.Domain.Option>()
                .HasOne(x => x.Product)
                .WithMany(x => x.Options)
                .HasForeignKey(x => x.ProductId);

            modelBuilder.Entity<Booking.Domain.Option>()
                .HasOne(x => x.BookedProduct)
                .WithMany(x => x.Options)
                .HasForeignKey(x => x.BookedProductId);

            modelBuilder.Entity<Booking.Domain.Option>()
                .HasOne(x => x.BookableProduct)
                .WithMany(x => x.Options)
                .HasForeignKey(x => x.BookableProductId);

            modelBuilder.Entity<Booking.Domain.Option>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();
        }
    }
}
