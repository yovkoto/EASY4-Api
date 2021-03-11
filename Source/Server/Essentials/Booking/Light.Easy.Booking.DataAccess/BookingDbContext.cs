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
    }
}
