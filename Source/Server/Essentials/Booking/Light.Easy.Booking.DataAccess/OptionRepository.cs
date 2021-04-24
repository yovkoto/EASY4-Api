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

    public class OptionRepository : EntityFrameworkReadWriteRepository<Option, int, DbContext>, IOptionRepository
    {
        private readonly DbContext dbContext;

        public OptionRepository(DbContext dbContext)
            : base()
        {
            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        protected override DbSet<Option> GetEntities(DbContext context)
        {
            return this.GetDbContext().Set<Option>();
        }

        protected override int GetKey(Option entity)
        {
            return entity.id;
        }

        protected override DbContext GetDbContext()
        {
            return this.dbContext;
        }

        public async Task<Option> GetEntityAsync(int key)
        {
            try
            {
                return await this.Query().Where(x => x.id == key)
                    .FirstOrDefaultAsync();
            }
            catch (Exception e) {
                Console.WriteLine(e);

                throw e;
            }
        }
    }
}
