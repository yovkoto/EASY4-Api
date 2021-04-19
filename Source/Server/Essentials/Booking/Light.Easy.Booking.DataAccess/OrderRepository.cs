namespace Light.Easy.Booking.DataAccess
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Models.DTO.Booking;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class OrderRepository : EntityFrameworkReadWriteRepository<Order, Guid, DbContext>, IOrderRepository
    {
        private readonly DbContext dbContext;

        public OrderRepository(DbContext dbContext)
            : base()
        {
            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        protected override DbSet<Order> GetEntities(DbContext context)
        {
            return this.GetDbContext().Set<Order>();
        }

        protected override Guid GetKey(Order entity)
        {
            return entity.id;
        }

        protected override DbContext GetDbContext()
        {
            return this.dbContext;
        }

        public async Task<Order> GetEntityAsync(Guid key)
        {
            try
            {
                return await this.Query().Where(x => x.id == key)
                    .Include(x => x.documents)
                    .Include(x => x.contract)
                    .FirstOrDefaultAsync();
            }
            catch (Exception e) {
                Console.WriteLine(e);

                throw e;
            }
        }

        public async Task<Order> AddDocument(Guid orderId, 
            string username,
            Easy.Domain.Shared.Models.Document document)
        {
            var order = await this.GetEntityAsync(orderId);

            if (order != null)
            {
                if (order.documents == null)
                    order.documents = new List<Document>();

                order.documents.Add(new Document()
                {
                    username = username,
                    created = DateTime.Now,
                    documentType = document.type,
                    contentType = document.contentType,
                    name = document.name
                });

                this.dbContext.SaveChanges();
            }

            return order;
        }
    }
}
