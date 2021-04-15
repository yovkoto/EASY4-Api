namespace Light.Easy.Booking.DataAccess
{
    using Light.Easy.Booking.Domain;
    using Microsoft.Extensions.Configuration;
    using Microsoft.EntityFrameworkCore;
    using Light.Easy.Domain.DataAccess;

    //public class BookingDbContext : SqlServerDbContext
    //{
    //    private readonly string connectionString;

    //    public BookingDbContext(IConfiguration configuration)
    //    {
    //        this.connectionString = configuration.GetConnectionString(typeof(BookingDbContext).Name);
    //    }

    //    public override string ConnectionString
    //    {
    //        get
    //        {
    //            return this.connectionString;
    //        }
    //    }

    //    public DbSet<Process> Processes { get; set; }

    //    public DbSet<Order> Orders { get; set; }

    //    public DbSet<Step> Steps { get; set; }

    //    public DbSet<Document> Documents { get; set; }

    //    public DbSet<Customer> Customers { get; set; }

    //    public DbSet<Booking.Domain.Product> Products { get; set; }

    //    public DbSet<Booking.Domain.Option> Options { get; set; }

    //    public DbSet<ContractCancellation> ContractCancellation { get; set; }

    //    protected override void OnModelCreating(ModelBuilder modelBuilder)
    //    {
    //        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BookingDbContext).Assembly);

    //        modelBuilder.Entity<Process>()
    //            .HasKey(x => x.id);

    //        modelBuilder.Entity<Process>()
    //            .Property(x => x.id)
    //            .ValueGeneratedOnAdd();

    //        modelBuilder.Entity<Process>()
    //            .HasOne(x => x.customer)
    //            .WithOne(x => x.process)
    //            .HasForeignKey<Customer>(x => x.processId);

    //        modelBuilder.Entity<Process>()
    //            .HasMany(x => x.orders);

    //        modelBuilder.Entity<Customer>()
    //            .HasKey(x => x.id);

    //        modelBuilder.Entity<Customer>()
    //            .Property(x => x.id)
    //            .ValueGeneratedOnAdd();

    //        modelBuilder.Entity<Customer>()
    //            .HasMany(x => x.contracts)
    //            .WithOne(x => x.customer);

    //        modelBuilder.Entity<Payment>()
    //            .Property(x => x.id)
    //            .ValueGeneratedOnAdd();

    //        modelBuilder.Entity<Payment>()
    //            .HasOne(x => x.customer)
    //            .WithOne(x => x.payment)
    //            .HasForeignKey<Payment>(x => x.customerId);

    //        modelBuilder.Entity<Contract>()
    //            .Property(x => x.id)
    //            .ValueGeneratedOnAdd();

    //        modelBuilder.Entity<Contract>()
    //            .HasMany(x => x.bookableProducts)
    //            .WithOne(x => x.contract)
    //            .HasForeignKey(x => x.contractId);

    //        modelBuilder.Entity<Contract>()
    //            .HasOne(x => x.bookedProduct)
    //            .WithOne(x => x.contract)
    //            .HasForeignKey<BookedProduct>(x => x.contractId);

    //        modelBuilder.Entity<Contract>()
    //            .HasOne(x => x.contractCancellation)
    //            .WithOne(x => x.contract)
    //            .HasForeignKey<ContractCancellation>(x => x.contractId);

    //        modelBuilder.Entity<ContractCancellation>()
    //            .Property(x => x.id)
    //            .ValueGeneratedOnAdd();

    //        // modelBuilder.Entity<ContractCancellation>()
    //        //     .HasOne(x => x.contract)
    //        //     .WithOne(x => x.contractCancellation)
    //        //     .HasForeignKey<Contract>(x => x.contractId);

    //        modelBuilder.Entity<BookableProduct>()
    //            .Property(x => x.id)
    //            .ValueGeneratedOnAdd();

    //        modelBuilder.Entity<BookedProduct>()
    //            .Property(x => x.id)
    //            .ValueGeneratedOnAdd();

    //        modelBuilder.Entity<HardwareContract>()
    //            .Property(x => x.id)
    //            .ValueGeneratedOnAdd();

    //        modelBuilder.Entity<HardwareContract>()
    //            .HasOne(x => x.product)
    //            .WithMany(x => x.hardwareContracts)
    //            .HasForeignKey(x => x.productId);

    //        modelBuilder.Entity<BookableCondition>()
    //            .Property(x => x.id)
    //            .ValueGeneratedOnAdd();

    //        modelBuilder.Entity<BookableCondition>()
    //            .HasOne(x => x.product)
    //            .WithMany(x => x.conditions)
    //            .HasForeignKey(x => x.productId);

    //        modelBuilder.Entity<Booking.Domain.Hardware>()
    //            .Property(x => x.id)
    //            .ValueGeneratedOnAdd();

    //        modelBuilder.Entity<Booking.Domain.Hardware>()
    //            .HasOne(x => x.product)
    //            .WithMany(x => x.bookableHardware)
    //            .HasForeignKey(x => x.productId);

    //        modelBuilder.Entity<Order>()
    //            .HasKey(x => x.id);

    //        modelBuilder.Entity<Order>()
    //            .Property(x => x.id)
    //            .ValueGeneratedOnAdd();

    //        modelBuilder.Entity<Order>()
    //            .HasMany(x => x.products);

    //        modelBuilder.Entity<Order>()
    //            .HasMany(x => x.steps);

    //        modelBuilder.Entity<Order>()
    //            .HasMany(x => x.documents);

    //        modelBuilder.Entity<Document>()
    //            .HasKey(x => x.id);

    //        modelBuilder.Entity<Document>()
    //            .Property(x => x.id)
    //            .ValueGeneratedOnAdd();

    //        modelBuilder.Entity<DeliverySite>()
    //            .HasOne(x => x.order)
    //            .WithOne(x => x.deliverySite)
    //            .HasForeignKey<DeliverySite>(x => x.orderId);

    //        modelBuilder.Entity<DeliverySite>()
    //            .Property(x => x.id)
    //            .ValueGeneratedOnAdd();

    //        modelBuilder.Entity<InstallationSite>()
    //            .HasOne(x => x.order)
    //            .WithOne(x => x.installationSite)
    //            .HasForeignKey<InstallationSite>(x => x.orderId);

    //        modelBuilder.Entity<InstallationSite>()
    //            .Property(x => x.id)
    //            .ValueGeneratedOnAdd();

    //        modelBuilder.Entity<Mnp>()
    //            .HasOne(x => x.order)
    //            .WithOne(x => x.mnp)
    //            .HasForeignKey<Mnp>(x => x.orderId);

    //        modelBuilder.Entity<Mnp>()
    //            .Property(x => x.id)
    //            .ValueGeneratedOnAdd();

    //        modelBuilder.Entity<Booking.Domain.Product>()
    //            .Property(x => x.id)
    //            .ValueGeneratedOnAdd();

    //        modelBuilder.Entity<Booking.Domain.Option>()
    //            .HasOne(x => x.product)
    //            .WithMany(x => x.options)
    //            .HasForeignKey(x => x.productId);

    //        modelBuilder.Entity<Booking.Domain.Option>()
    //            .HasOne(x => x.bookedProduct)
    //            .WithMany(x => x.options)
    //            .HasForeignKey(x => x.bookedProductId);

    //        modelBuilder.Entity<Booking.Domain.Option>()
    //            .HasOne(x => x.bookableProduct)
    //            .WithMany(x => x.options)
    //            .HasForeignKey(x => x.bookableProductId);

    //        modelBuilder.Entity<Booking.Domain.Option>()
    //            .Property(x => x.id)
    //            .ValueGeneratedOnAdd();
    //    }
    //}
}
