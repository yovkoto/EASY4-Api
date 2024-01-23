namespace Light.Easy.Web.EPM.BusinessLogic
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Web.EPM.Abstractions;
    using Light.Easy.Web.EPM.DataAccess;
    using Light.Easy.Web.EPM.Domain;

    public class BlacklistService : IBlacklistService
    {
        private readonly IBlacklistRepository mainRepository;

        public BlacklistService(IBlacklistRepository mainRepository)
        {
            this.mainRepository = mainRepository;
        }

        public Task<Blacklist> Add(Blacklist entity)
        {
            throw new System.NotImplementedException();
        }

        public Task<IEnumerable<Blacklist>> AddRange(IEnumerable<Blacklist> entities)
        {
            throw new System.NotImplementedException();
        }

        public void Clear()
        {
            throw new System.NotImplementedException();
        }

        public async Task<IEnumerable<Blacklist>> Get() => await this.mainRepository.Get();

        public Task<Blacklist> GetByKey(params object[] keyValues)
        {
            throw new System.NotImplementedException();
        }

        public Task Remove(Blacklist entity)
        {
            throw new System.NotImplementedException();
        }

        public Task RemoveByKey(params object[] keyValues)
        {
            throw new System.NotImplementedException();
        }

        public Task Update(Blacklist entity)
        {
            throw new System.NotImplementedException();
        }
    }
}
