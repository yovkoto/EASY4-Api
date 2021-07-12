namespace Light.Easy.EPM.BusinessLogic
{
    using DataAccess.Abstractions;
    using Light.Easy.Domain.Data;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public class HardwareService : IHardwareService
    {
        private readonly IHardwareRepository mainRepository;

        public HardwareService(IHardwareRepository mainRepository)
        {
            this.mainRepository = mainRepository ?? throw new ArgumentNullException(nameof(mainRepository));
        }

        public async Task Add(Hardware entity)
        {
            await this.mainRepository.Add(entity);
        }

        public IEnumerable<Hardware> AddRange(IEnumerable<Hardware> entities) => throw new NotImplementedException();

        public async Task<Hardware> All()
        {
            return await this.mainRepository.Query().FirstOrDefaultAsync();
        }

        public void Clear() => throw new NotImplementedException();

        public async Task<IEnumerable<Hardware>> Get()
        {
            return await this.mainRepository
                .Query()
                .ToListAsync();
        }

        public async Task<Hardware> GetById(int key)
        {
            return await this.mainRepository
                .Query()
                .FirstOrDefaultAsync(x => x.Id == key);
        }

        public async Task<Hardware> GetByKey(string key)
        {
            return await this.mainRepository.Query().FirstOrDefaultAsync(x => x.Key == key);
        }

        public Task Remove(Hardware entity) => throw new NotImplementedException();
        public async Task RemoveByKey(int key)
        {
            var existing = await this.mainRepository.Query().AsNoTracking().FirstOrDefaultAsync(x => x.Id == key);

            if (existing == null)
            {
                throw new ArgumentNullException("Hardware does not exist!");
            }

            await this.mainRepository.Remove(existing);
        }

        public async Task Update(Hardware entity)
        {
            var existing = await this.mainRepository.Query().AsNoTracking().FirstOrDefaultAsync(x => x.Id == entity.Id);

            if (existing == null)
            {
                throw new ArgumentNullException("Hardware does not exist!");
            }

            await this.mainRepository.Update(entity);
        }
    }
}
