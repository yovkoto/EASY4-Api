namespace Light.Easy.Booking.DataAccess
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Log.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class OrderRepository : EntityFrameworkReadWriteRepository<Order, Guid, BookingDbContext>, IOrderRepository
    {
        private readonly BookingDbContext dbContext;

        public OrderRepository(BookingDbContext dbContext)
            : base()
        {
            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        protected override DbSet<Order> GetEntities(BookingDbContext context)
        {
            return this.GetDbContext().Set<Order>();
        }

        protected override Guid GetKey(Order entity)
        {
            return entity.id;
        }

        protected override BookingDbContext GetDbContext()
        {
            return this.dbContext;
        }

        protected Order GetEntity(Guid key)
        {
            return this.Query().Where(x => x.id == key)
                .Include(x => x.documents)
                .FirstOrDefault();
        }

        public Order AddDocument(Guid orderId, Easy.Domain.Shared.Models.Document document)
        {
            var order = this.GetEntity(orderId);

            if (order != null)
            {
                if (order.documents == null)
                    order.documents = new List<Document>();

                order.documents.Add(new Document()
                {
                    created = DateTime.Now,
                    documentType = document.type,
                    contentType = document.contentType,
                    filename = document.name
                });

                this.dbContext.SaveChanges();
            }

            return order;
        }
    }
}
