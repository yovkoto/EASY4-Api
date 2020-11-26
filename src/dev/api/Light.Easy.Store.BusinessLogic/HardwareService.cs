using Light.Easy.Store.DataAccess.Abstractions;
using Light.Easy.Store.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Light.Easy.Store.BusinessLogic
{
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
            return this.mainRepository.Query().ToList();
        }

        public Hardware GetById(int key)
        {
            return this.mainRepository.Query().FirstOrDefault(x => x.id == key);
        }

        public Hardware GetByKey(string key)
        {
            return this.mainRepository.Query().FirstOrDefault(x => x.key == key);
        }
    }
}
