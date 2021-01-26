namespace Light.Easy.Store.BusinessLogic
{
    using DataAccess.Abstractions;
    using Light.Easy.Domain.Data;
    using Microsoft.EntityFrameworkCore;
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

        public async Task<Hardware> All()
        {
            return await this.mainRepository.Query().FirstOrDefaultAsync();
        }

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
    }
}
