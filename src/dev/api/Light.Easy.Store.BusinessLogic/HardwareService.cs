namespace Light.Easy.Store.BusinessLogic
{
    using Light.Easy.Store.DataAccess.Abstractions;
    using Light.Easy.Store.Domain;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;


    public class HardwareService : IHardwareService
    {
        private readonly IHardwareRepository mainRepository;

        public HardwareService(IHardwareRepository mainRepository)
        {
            this.mainRepository = mainRepository ?? throw new ArgumentNullException(nameof(mainRepository));
        }

        public async Task<IQueryable<Hardware>> All()
        {
            return this.mainRepository.Query();
        }

        public IEnumerable<Hardware> Get()
        {
            return this.mainRepository
                .Query()
                .ToList();
        }

        public Hardware GetById(int key)
        {
            return this.mainRepository
                .Query()
                .FirstOrDefault(x => x.Id == key);
        }

        public Hardware GetByKey(string key)
        {
            return this.mainRepository.Query().FirstOrDefault(x => x.Key == key);
        }
    }
}
