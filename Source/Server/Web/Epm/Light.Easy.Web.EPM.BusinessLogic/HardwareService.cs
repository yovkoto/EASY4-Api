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

        public HardwareService(IHardwareRepository mainRepository) => this.mainRepository = mainRepository;

        public async Task Add(Hardware entity) => await this.mainRepository.Add(entity);

        public async Task<IEnumerable<Hardware>> AddRange(IEnumerable<Hardware> entities) => await this.mainRepository.AddRange(entities);

        public void Clear() => throw new NotImplementedException();

        public async Task<IEnumerable<Hardware>> Get() => await this.mainRepository.Get();

        public async Task<Hardware> GetByKey(params object[] keyValues) => await this.mainRepository.Query().FirstOrDefaultAsync(x => x.Key == keyValues[0].ToString());

        public async Task Remove(Hardware entity) => await this.mainRepository.Remove(entity);

        public async Task RemoveByKey(params object[] keyValues)
        {
            var existing = await this.mainRepository.GetByKey(keyValues);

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
