namespace Light.Easy.Booking.DataAccess
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;

    public class OrderRepository : EntityFrameworkReadWriteRepository<Order, DbContext>, IOrderRepository
    {
        private readonly DbContext dbContext;

        public OrderRepository(BookingDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;

        public async Task<Order> AddDocument(
            Guid orderId,
            string username,
            Easy.Domain.Shared.Models.Document document)
        {
            var order = await this.Query()
                    .Include(x => x.Documents)
                    .Include(x => x.Contract)
                    .FirstOrDefaultAsync(x => x.Id == orderId);

            if (order != null)
            {
                if (order.Documents == null)
                {
                    order.Documents = new List<Document>();
                }

                order.Documents.Add(new Document()
                {
                    Username = username,
                    Created = DateTime.Now,
                    DocumentType = document.Type,
                    ContentType = document.ContentType,
                    Name = document.Name
                });

                await this.GetDbContext().SaveChangesAsync();
            }

            return order;
        }
    }
}
