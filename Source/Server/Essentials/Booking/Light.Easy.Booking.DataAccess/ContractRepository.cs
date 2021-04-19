using Light.Easy.Booking.DataAccess.Abstractions;
using Light.Easy.Booking.Domain;
using Light.Easy.Domain.DataAccess;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Light.Easy.Booking.DataAccess
{
    public class ContractRepository : EntityFrameworkReadWriteRepository<Contract, int, DbContext>, IContractRepository
    {
        private readonly DbContext dbContext;

        public ContractRepository(DbContext dbContext)
            => this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));

        public async Task<Contract> GetByOrderId(Guid orderId)
            => await this.GetEntities(this.GetDbContext())
                .FirstOrDefaultAsync(x => x.orderId == orderId);

        public virtual async Task<Contract> GetEntityAsync(int id)
            => await this.GetEntities(this.GetDbContext())
                .FirstOrDefaultAsync(x => x.id == id);

        protected override DbContext GetDbContext()
                    => this.dbContext;

        protected override DbSet<Contract> GetEntities(DbContext context)
            => this.GetDbContext()
                .Set<Contract>();

        protected override int GetKey(Contract entity) => throw new NotImplementedException();

    }
}
