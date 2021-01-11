using Light.Easy.Core.Abstractions;
using Light.Easy.Store.DataAccess.Abstractions;
using Light.Easy.Store.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Light.Easy.Store.BusinessLogic
{
    public class OptionService : IOptionService
    {
        private readonly IOptionRepository mainRepository;

        public OptionService(IOptionRepository mainRepository)
        {
            this.mainRepository = mainRepository ?? throw new ArgumentNullException(nameof(mainRepository));
        }

        public async Task<IQueryable<Option>> All()
        {
            return this.mainRepository.Query()
                .Include(x => x.ExcludesOptions);
        }

        public IEnumerable<Option> Get()
        {
            return this.mainRepository.Query().ToList();
        }

        public Option GetById(int key)
        {
            return this.mainRepository.Query().FirstOrDefault(x => x.id == key);
        }

        public Option GetByKey(string key)
        {
            return this.mainRepository.Query().FirstOrDefault(x => x.key == key);
        }
    }
}
