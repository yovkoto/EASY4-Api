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

    public class ContractRepository : EntityFrameworkReadWriteRepository<Contract, DbContext>, IContractRepository
    {
        private readonly DbContext dbContext;
        private readonly IOptionRepository optionRepository;

        public ContractRepository(BookingDbContext dbContext, IOptionRepository optionRepository)
        {
            this.optionRepository = optionRepository;
            this.dbContext = dbContext;
        }

        public async Task<Contract> GetByOrderId(Guid orderId) => await this.Query().FirstOrDefaultAsync(x => x.OrderId == orderId);

        protected override DbContext GetDbContext() => this.dbContext;

        public async Task AddOptionToContract(OptionDTO option) => await this.optionRepository.Add(MappingProfile.MapperInstance.Map<Option>(option));
    }
}
