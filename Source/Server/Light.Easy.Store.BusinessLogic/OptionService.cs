namespace Light.Easy.Store.BusinessLogic
{
    using DataAccess.Abstractions;
    using Light.Easy.Domain.Data;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;


    public class OptionService : IOptionService
    {
        private readonly IOptionRepository mainRepository;

        public OptionService(IOptionRepository mainRepository)
        {
            this.mainRepository = mainRepository ?? throw new ArgumentNullException(nameof(mainRepository));
        }

        public async Task<Option> All()
        {
            return await this.mainRepository.Query()
                .Include(x => x.ExcludesOptions)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Option>> Get()
        {
            return await this.mainRepository.Query().ToListAsync();
        }

        public async Task<Option> GetById(int key)
        {
            return await this.mainRepository.Query().FirstOrDefaultAsync(x => x.Id == key);
        }

        public async Task<Option> GetByKey(string key)
        {
            return await this.mainRepository.Query().FirstOrDefaultAsync(x => x.Key == key);
        }
    }
}
