namespace Light.Easy.EPM.BusinessLogic
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public class HardwareService : IHardwareService
    {
        private readonly IHardwareRepository mainRepository;

        public HardwareService(IHardwareRepository mainRepository) => this.mainRepository = mainRepository;

        public async Task<Hardware> Add(Hardware entity) => await this.mainRepository.Add(entity);

        public async Task<IEnumerable<Hardware>> AddRange(IEnumerable<Hardware> entities) => await this.mainRepository.AddRange(entities);

        public void Clear() => throw new NotImplementedException();

        public async Task<Dictionary<string, Hardware>> Get() => await this.mainRepository.Get();

        public async Task<Hardware> GetByKey(params object[] keyValues) => await this.mainRepository.GetByKey(keyValues);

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
            var existing = await this.mainRepository.GetByKey(entity.Key);

            if (existing == null)
            {
                throw new ArgumentNullException("Hardware does not exist!");
            }

            await this.mainRepository.Update(entity);
        }

        public async Task<Hardware> GetCached(string key) => await this.mainRepository.GetCachedAsync(key);

        Task<IEnumerable<Hardware>> IReadService<Hardware>.Get()
        {
            throw new NotImplementedException();
        }
    }
}
