namespace Light.Easy.GraphQL.Domain
{
    using HotChocolate;
    using Light.Easy.Booking.DataAccess;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public class BookingProcessQuery
    {
        public IQueryable<Booking.Domain.Process> GetBooks([Service] BookingDbContext context)
        {
            return context.Process;
        }

        public Booking.Domain.Process GetBookById(Guid id, [Service] BookingDbContext context)
        {
            return context.Process.FirstOrDefault(b => b.Id == id);
        }
    }

}
