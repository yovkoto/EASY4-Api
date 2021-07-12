namespace Light.Easy.Booking.DataAccess
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Domain.Services.Mapping;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Threading.Tasks;

    public class ContractRepository : EntityFrameworkReadWriteRepository<Contract, int, DbContext>, IContractRepository
    {
        private readonly DbContext dbContext;
        private readonly IOptionRepository optionRepository;

        public ContractRepository(BookingDbContext dbContext,
            IOptionRepository optionRepository)
        {
            this.optionRepository = optionRepository;

            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        public async Task<Contract> GetByOrderId(Guid orderId)
            => await this.GetEntities(this.GetDbContext())
                .FirstOrDefaultAsync(x => x.OrderId == orderId);

        public virtual async Task<Contract> GetEntityAsync(int id)
            => await this.GetEntities(this.GetDbContext())
                .FirstOrDefaultAsync(x => x.Id == id);

        protected override DbContext GetDbContext()
                    => this.dbContext;

        protected override DbSet<Contract> GetEntities(DbContext context)
            => this.GetDbContext()
                .Set<Contract>();

        protected override int GetKey(Contract entity) => throw new NotImplementedException();

        public async Task AddOptionToContract(OptionDTO option)
        {
            await this.optionRepository.Add(MappingProfile.MapperInstance.Map<Option>(option));
        }
    }
}
