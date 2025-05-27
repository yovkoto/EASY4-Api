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
        private readonly IDigitalSignArchiveRepository digitalSignArchiveRepository;

        public OrderRepository(BookingDbContext dbContext, IDigitalSignArchiveRepository digitalSignArchiveRepository)
            : base()
        {
            this.dbContext = dbContext;
            this.digitalSignArchiveRepository = digitalSignArchiveRepository;
        }

        public async Task<Order> AddDocuments(
            Guid orderId,
            string username,
            IList<Easy.Domain.Shared.Models.Document> documents)
        {
            var order = await this.Query()
                    .Include(x => x.Documents)
                    .Include(x => x.Contract)
                    .Include(x => x.Products)
                        .ThenInclude(x => x.Options)
                    .FirstOrDefaultAsync(x => x.Id == orderId);

            var archive = await this.digitalSignArchiveRepository.Load(orderId);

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
                        IdNowRemoteOrderId = archive?.RemoteOrderId,
                    });
                }

                await this.GetDbContext().SaveChangesAsync();
            }

            return order;
        }

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
