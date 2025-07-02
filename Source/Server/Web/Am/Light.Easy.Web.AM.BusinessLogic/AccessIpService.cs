namespace Light.Easy.Web.AM.BusinessLogic
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class AccessIpService : IAccessIpService
    {
        private readonly IAccessIpRepository mainRepository;
        private readonly AmDbContext dbContext;

        public AccessIpService(
            IAccessIpRepository mainRepository,
            AmDbContext dbContext)
        {
            this.dbContext = dbContext;
            this.mainRepository = mainRepository;
        }

        public async Task<AccessIpDTO> Add(AccessIpDTO entity)
        {
            var accessIpEntity = MappingProfile.MapperInstance.Map<AccessIp>(entity);
            var addedIp = await this.mainRepository.Add(accessIpEntity);
            return MappingProfile.MapperInstance.Map<AccessIpDTO>(addedIp);
        }

        public async Task<IEnumerable<AccessIpDTO>> AddRange(IEnumerable<AccessIpDTO> entities)
        {
            var accessIps = MappingProfile.MapperInstance.Map<IEnumerable<AccessIp>>(entities);
            var addedIps = await this.mainRepository.AddRange(accessIps);
            return MappingProfile.MapperInstance.Map<IEnumerable<AccessIpDTO>>(addedIps);
        }

        public async void Clear() => await this.mainRepository.Clear();

        public async Task<IEnumerable<AccessIpDTO>> Get()
        {
            var entities = await this.mainRepository.Get();
            return MappingProfile.MapperInstance.Map<IEnumerable<AccessIpDTO>>(entities);
        }

        public async Task<AccessIpDTO> GetByIp(string ip)
        {
            var result = await this.mainRepository
                .Query()
                .FirstOrDefaultAsync(x => x.Ip.Contains(ip));

            if (result == null)
            {
                throw new EasyException(ErrorCodes.Container.Am.IpNotFound, "Ip was not found");
            }

            return MappingProfile.MapperInstance.Map<AccessIpDTO>(result);
        }

        public async Task<AccessIpDTO> GetByKey(params object[] keyValues)
        {
            if (keyValues == null || keyValues.Length == 0)
            {
                throw new EasyException(ErrorCodes.Container.Am.KeyNotProvided);
            }

            var keys = keyValues
                .Where(x => x != null && int.TryParse(x.ToString(), out _))
                .Select(x => int.Parse(x.ToString()))
                .ToList();

            var ip = await this.mainRepository
                .Query()
                .Include(i => i.User)
                .Include(i => i.Account)
                .Include(i => i.Application)
                .FirstOrDefaultAsync(i => keys.Contains(i.Id));

            if (ip == null)
            {
                throw new EasyException(ErrorCodes.Container.Am.IpNotFound);
            }

            return MappingProfile.MapperInstance.Map<AccessIpDTO>(ip);
        }

        public async Task<IEnumerable<AccessIp>> GetByAccountIdAndApplicationId(string accountId, Guid applicationId)
        {
            return await this.mainRepository
                .Query()
                .Where(x => x.AccountId == accountId && x.ApplicationId == applicationId)
                .ToListAsync();
        }

        public async Task Remove(AccessIpDTO entity)
        {
            var accessIp = MappingProfile.MapperInstance.Map<AccessIp>(entity);
            await this.mainRepository.Remove(accessIp);
        }

        public async Task RemoveByKey(params object[] keyValues)
        {
            var ip = await this.mainRepository.GetByKey(keyValues);

            if (ip == null)
            {
                throw new EasyException(ErrorCodes.Container.Am.IpNotFound);
            }

            await this.mainRepository.Remove(ip);
        }

        public async Task Update(AccessIpDTO entity)
        {
            var originalIp = await this.mainRepository
                .Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == entity.Id);

            if (originalIp == null)
            {
                throw new EasyException(ErrorCodes.Container.Am.IpNotFound);
            }

            var newIp = MappingProfile.MapperInstance.Map<AccessIp>(entity);

            await this.mainRepository.Update(originalIp, newIp, typeof(AccessIpDTO));
        }
    }
}
