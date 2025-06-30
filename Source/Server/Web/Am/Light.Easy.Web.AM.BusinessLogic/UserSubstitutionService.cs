namespace Light.Easy.Web.AM.BusinessLogic
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain.Filter;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class UserSubstitutionService : IUserSubstitutionService
    {
        private readonly IUserSubstitutionRepository mainRepository;
        private readonly AmDbContext dbContext;

        public UserSubstitutionService(
            IUserSubstitutionRepository mainRepository,
            AmDbContext dbContext)
        {
            this.dbContext = dbContext;
            this.mainRepository = mainRepository;
        }

        public async Task<UserSubstitutionDTO> Add(UserSubstitutionDTO entity)
        {
            var userSubEntity = MappingProfile.MapperInstance.Map<UserSubstitution>(entity);
            var addedIp = await this.mainRepository.Add(userSubEntity);
            return MappingProfile.MapperInstance.Map<UserSubstitutionDTO>(addedIp);
        }

        public async Task<IEnumerable<UserSubstitutionDTO>> AddRange(IEnumerable<UserSubstitutionDTO> entities)
        {
            var userSubs = MappingProfile.MapperInstance.Map<IEnumerable<UserSubstitution>>(entities);
            var addedIps = await this.mainRepository.AddRange(userSubs);
            return MappingProfile.MapperInstance.Map<IEnumerable<UserSubstitutionDTO>>(addedIps);
        }

        public async void Clear() => await this.mainRepository.Clear();

        public async Task<UserSubFilterResponse> Filter(IPrincipal principal, UserSubFilterCriteria model)
        {
            var entities = await this.mainRepository
                .Query()
                .AsNoTracking()
                .Include(e => e.Source)
                .Include(e => e.Target)
                .Where(x => x.Source.Username == principal.Identity.Name || x.Target.Username == principal.Identity.Name)
                .Where(e => e.Source.Username.Contains(model.Needle ?? string.Empty) || e.Target.Username.Contains(model.Needle ?? string.Empty))
                .OrderByDescending(x => x.From)
                .ToListAsync();

            var userSubs = MappingProfile.MapperInstance.Map<IEnumerable<UserSubstitutionDTO>>(entities);

            UserSubFilterResponse res = new UserSubFilterResponse()
            {
                Paging = model.Paging
            };

            res.Paging.All = userSubs.Count();

            res.UserSubstitutions = userSubs;

            return res;
        }

        public async Task<IEnumerable<UserSubstitutionDTO>> Get()
        {
            var entities = await this.mainRepository.Get();
            return MappingProfile.MapperInstance.Map<IEnumerable<UserSubstitutionDTO>>(entities);
        }

        public async Task<UserSubstitutionDTO> GetByKey(params object[] keyValues)
        {
            if (keyValues == null || keyValues.Length == 0)
            {
                throw new EasyException(ErrorCodes.Container.Am.KeyNotProvided);
            }

            var keys = keyValues
                .Where(x => x != null && Guid.TryParse(x.ToString(), out _))
                .Select(x => Guid.Parse(x.ToString()))
                .ToList();

            var userSub = await this.mainRepository
                .Query()
                .Include(us => us.Source)
                .Include(us => us.Target)
                .FirstOrDefaultAsync(i => keys.Contains(i.Id));

            if (userSub == null)
            {
                throw new EasyException(ErrorCodes.Container.Am.UserSubstitutionNotFound);
            }

            return MappingProfile.MapperInstance.Map<UserSubstitutionDTO>(userSub);
        }

        public async Task Remove(UserSubstitutionDTO entity)
        {
            var userSub = MappingProfile.MapperInstance.Map<UserSubstitution>(entity);
            await this.mainRepository.Remove(userSub);
        }

        public async Task RemoveByKey(params object[] keyValues)
        {
            var userSub = await this.mainRepository.GetByKey(keyValues);

            if (userSub == null)
            {
                throw new EasyException(ErrorCodes.Container.Am.UserSubstitutionNotFound);
            }

            await this.mainRepository.Remove(userSub);
        }

        public async Task Update(UserSubstitutionDTO entity)
        {
            var originalUserSub = await this.mainRepository
                .Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == entity.Id);

            if (originalUserSub == null)
            {
                throw new EasyException(ErrorCodes.Container.Am.UserSubstitutionNotFound);
            }

            var newUserSub = MappingProfile.MapperInstance.Map<UserSubstitution>(entity);

            await this.mainRepository.Update(originalUserSub, newUserSub, typeof(UserSubstitutionDTO));
        }
    }
}
