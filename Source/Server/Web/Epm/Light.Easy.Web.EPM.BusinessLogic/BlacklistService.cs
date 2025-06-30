namespace Light.Easy.Web.EPM.BusinessLogic
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.EPM.Abstractions;
    using Light.Easy.Web.EPM.Domain.Filter;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public class BlacklistService : IBlacklistService
    {
        private readonly IBlacklistRepository mainRepository;

        public BlacklistService(IBlacklistRepository mainRepository) => this.mainRepository = mainRepository;

        public async Task<Blacklist> Add(Blacklist entity) => await this.mainRepository.Add(entity);

        public Blacklist Create(Blacklist entity) => this.mainRepository.Create(entity);

        public async Task<IEnumerable<Blacklist>> AddRange(IEnumerable<Blacklist> entities) => await this.mainRepository.AddRange(entities);

        public void Clear()
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Blacklist>> Get() => await this.mainRepository.Get();

        public async Task<Blacklist> GetByKey(params object[] keyValues) => await this.mainRepository.GetByKey(keyValues[0]);

        public Task<Blacklist> GetCached(string key)
        {
            throw new NotImplementedException();
        }

        public async Task Remove(Blacklist entity) => await this.mainRepository.Remove(entity);

        public async Task RemoveByKey(params object[] keyValues)
        {
            var existing = await this.mainRepository.GetByKey(keyValues);

            if (existing == null)
            {
                throw new ArgumentNullException("Hardware does not exist!");
            }

            await this.mainRepository.Remove(existing);
        }

        public async Task DeleteItem(string id)
        {
            await this.mainRepository.DeleteItem(id);
        }

        public async Task UpdateItem(Blacklist entity)
        {
            await this.mainRepository.UpdateItem(entity);
        }

        public async Task<LinqFilterResponse> LinqFilter(BlacklistFilterCriteria model)
        {
            return await this.mainRepository.LinqFilter(model);
        }

        public Task Update(Blacklist entity)
        {
            throw new NotImplementedException();
        }
    }
}