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

        public async Task<Order> AddDocuments(
            Guid orderId,
            string username,
            IList<Easy.Domain.Shared.Models.Document> documents,
            string idNowRemoteOrderId)
        {
            var order = await this.Query()
                    .Include(x => x.Documents)
                    .Include(x => x.Contract)
                    .Include(x => x.Products)
                        .ThenInclude(x => x.Options)
                    .FirstOrDefaultAsync(x => x.Id == orderId);

            if (order != null)
            {
                order.Documents ??= new List<Document>();

                foreach (var d in documents)
                {
                    order.Documents.Add(new Document()
                    {
                        Username = username,
                        Created = DateTime.Now,
                        DocumentType = d.Type,
                        ContentType = d.ContentType,
                        Name = d.Name,
                        IdNowRemoteOrderId = idNowRemoteOrderId
                    });
                }

                await this.GetDbContext().SaveChangesAsync();
            }

            return order;
        }

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
