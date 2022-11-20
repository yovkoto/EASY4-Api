namespace Light.Easy.Web.AM.BusinessLogic
{
    using Light.Easy.Domain.Data.DTO.Vodafone;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Abstractions;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;
    using System.Linq;
    using Microsoft.EntityFrameworkCore;
    using Light.Easy.Domain.Services.Mapping;

    public class VodafoneService : IVodafoneService
    {
        private readonly IVodafoneRepository mainRepository;
        private readonly AmDbContext dbContext;

        public VodafoneService(IVodafoneRepository mainRepository,
            AmDbContext dbContext)
        {
            this.dbContext = dbContext;
            this.mainRepository = mainRepository;
        }

        public async Task<ControllerDTO> Add(ControllerDTO entity)
        {
            var controller = MappingProfile.MapperInstance.Map<VodafoneController>(entity);
            var dto = await this.mainRepository.Add(controller);
            return MappingProfile.MapperInstance.Map<ControllerDTO>(dto);
        }

        public Task<IEnumerable<ControllerDTO>> AddRange(IEnumerable<ControllerDTO> entities) => throw new NotSupportedException();

        public void Clear() => throw new NotSupportedException();

        public async Task<IEnumerable<ControllerDTO>> Get() =>
            MappingProfile.MapperInstance.Map<IEnumerable<VodafoneController>, IEnumerable<ControllerDTO>>(await this.mainRepository.Get());

        /// <summary>
        /// in ths case the UniqueId is the key
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public async Task<ControllerDTO> GetByKey(params object[] keyValues)
        {
            var all = keyValues
                .Where(x => x != null)
                .Select(x => x.ToString())
                .ToList();

            var b = await this.mainRepository.Query()
                  .Where(x => all.Contains(x.UniqueId))
                  .FirstOrDefaultAsync();

            return MappingProfile.MapperInstance.Map<ControllerDTO>(b);
        }

        public async Task Remove(ControllerDTO model)
        {
            var user = MappingProfile.MapperInstance.Map<VodafoneController>(model);
            await this.mainRepository.Remove(user);
        }

        public async Task RemoveByKey(params object[] keyValues)
        {
            var existing = await this.mainRepository.GetByKey(keyValues);

            if (existing == null)
            {
                throw new ArgumentNullException("Brand does not exist!");
            }

            await this.mainRepository.Remove(existing);
        }

        public async Task Update(ControllerDTO entity)
        {
            var existing = await this.mainRepository.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UniqueId == entity.UniqueId);

            await this.mainRepository.Update(existing);
        }
    }
}
