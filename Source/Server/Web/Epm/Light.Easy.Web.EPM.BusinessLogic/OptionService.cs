namespace Light.Easy.EPM.BusinessLogic
{
    using Light.Easy.Domain.Data;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public class OptionService : IOptionService
    {
        private readonly IOptionRepository mainRepository;

        public OptionService(IOptionRepository mainRepository) => this.mainRepository = mainRepository;

        public async Task<Option> Add(Option entity) => await this.mainRepository.Add(entity);

        public async Task<IEnumerable<Option>> AddRange(IEnumerable<Option> entities) => await this.mainRepository.AddRange(entities);

        public async Task<Option> All()
        {
            return await this.mainRepository.Query()
                .Include(x => x.ExcludesOptions)
                .FirstOrDefaultAsync();
        }

        public void Clear() => throw new NotImplementedException();

        public async Task<IEnumerable<Option>> Get() => await this.mainRepository.Get();

        public async Task<Option> GetByKey(params object[] keyValues) => await this.mainRepository.GetByKey(keyValues);

        public async Task Remove(Option entity) => await this.mainRepository.Remove(entity);

        public async Task RemoveByKey(params object[] keyValues)
        {
            var existing = await this.mainRepository.GetByKey(keyValues);

            if (existing == null)
            {
                throw new ArgumentNullException("Option does not exist!");
            }

            await this.mainRepository.Remove(existing);
        }

        public async Task Update(Option entity)
        {
            var existing = await this.mainRepository.GetByKey(entity.Key);

            if (existing == null)
            {
                throw new ArgumentNullException("Option does not exist!");
            }

            await this.mainRepository.Update(entity);
        }

        public async Task<Option> GetCached(string key) => await this.mainRepository.GetCachedAsync(key);
    }
}
