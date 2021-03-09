using Light.Easy.Booking.Domain;
using Light.Easy.Domain.DataAccess;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;

namespace Light.Easy.Web.Log.DataAccess
{
    public class BookingDbContext : SqlServerDbContext
    {
        private readonly string connectionString;

        public BookingDbContext(IConfiguration configuration) : base()
        {
            this.connectionString = configuration.GetConnectionString("booking");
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

        public DbSet<Product> products { get; set; }

        public DbSet<Option> options { get; set; }
    }
}
