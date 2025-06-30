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

    public class AccessTokenService : IAccessTokenService
    {
        private readonly IAccessTokenRepository mainRepository;
        private readonly AmDbContext dbContext;

        public AccessTokenService(
            IAccessTokenRepository mainRepository,
            AmDbContext dbContext)
        {
            this.dbContext = dbContext;
            this.mainRepository = mainRepository;
        }

        public async Task<AccessTokenDTO> Add(AccessTokenDTO entity)
        {
            var accessTokenEntity = MappingProfile.MapperInstance.Map<AccessToken>(entity);
            var addedToken = await this.mainRepository.Add(accessTokenEntity);
            return MappingProfile.MapperInstance.Map<AccessTokenDTO>(addedToken);
        }

        public async Task<IEnumerable<AccessTokenDTO>> AddRange(IEnumerable<AccessTokenDTO> entities)
        {
            var accessTokens = MappingProfile.MapperInstance.Map<IEnumerable<AccessToken>>(entities);
            var addedTokens = await this.mainRepository.AddRange(accessTokens);
            return MappingProfile.MapperInstance.Map<IEnumerable<AccessTokenDTO>>(addedTokens);
        }

        public async void Clear() => await this.mainRepository.Clear();

        public async Task<IEnumerable<AccessTokenDTO>> Get()
        {
            var entities = await this.mainRepository.Get();
            return MappingProfile.MapperInstance.Map<IEnumerable<AccessTokenDTO>>(entities);
        }

        public async Task<AccessTokenDTO> GetByKey(params object[] keyValues)
        {
            if (keyValues == null || keyValues.Length == 0)
            {
                throw new EasyException(ErrorCodes.Container.Am.KeyNotProvided);
            }

            var keys = keyValues
                .Where(x => x != null && int.TryParse(x.ToString(), out _))
                .Select(x => int.Parse(x.ToString()))
                .ToList();

            var token = await this.mainRepository
                .Query()
                .Include(t => t.User)
                .Include(i => i.Account)
                .Include(t => t.Application)
                .FirstOrDefaultAsync(t => keys.Contains(t.Id));

            if (token == null)
            {
                throw new EasyException(ErrorCodes.Container.Am.AccessTokenNotFound);
            }

            return MappingProfile.MapperInstance.Map<AccessTokenDTO>(token);
        }

        public async Task Remove(AccessTokenDTO entity)
        {
            var accessToken = MappingProfile.MapperInstance.Map<AccessToken>(entity);
            await this.mainRepository.Remove(accessToken);
        }

        public async Task RemoveByKey(params object[] keyValues)
        {
            var token = await this.mainRepository.GetByKey(keyValues);

            if (token == null)
            {
                throw new EasyException(ErrorCodes.Container.Am.AccessTokenNotFound);
            }

            await this.mainRepository.Remove(token);
        }

        public async Task<bool> TokenIsValid(Guid userId, string token, string applicationKey)
        {
            return await this.mainRepository
                .Query()
                .Include(t => t.Application)
                .AnyAsync(t => t.UserId == userId && t.Token == token && t.Application.Key == applicationKey);
        }

        public async Task<bool> TokenIsValidByAccountId(string accountId, string token, string applicationKey)
        {
            return await this.mainRepository
                .Query()
                .Include(t => t.Application)
                .AnyAsync(t => t.AccountId == accountId && t.Token == token && t.Application.Key == applicationKey);
        }

        public async Task Update(AccessTokenDTO entity)
        {
            var originalToken = await this.mainRepository
                .Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == entity.Id);

            if (originalToken == null)
            {
                throw new EasyException(ErrorCodes.Container.Am.AccessTokenNotFound);
            }

            var newToken = MappingProfile.MapperInstance.Map<AccessToken>(entity);

            await this.mainRepository.Update(originalToken, newToken, typeof(AccessTokenDTO));
        }
    }
}
