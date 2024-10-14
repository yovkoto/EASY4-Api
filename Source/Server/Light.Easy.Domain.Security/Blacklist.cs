namespace Light.Easy.Domain.Security
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Web.Utils;
    using Microsoft.Extensions.DependencyInjection;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public class Blacklist
    {
        private readonly ICache cache;

        public Blacklist(ICache cache)
        {
            this.cache = cache;
        }

        public static Blacklist CreteInstance() => new Blacklist(EasyServiceLocator.ServiceProvider.GetService<ICache>());

        public async Task<bool> CheckTokenAsync(string key)
        {
            var t = await this.cache.GetObjectAsync<BlacklistCacheItem>(new BlacklistCacheItem(key));

            if (t != null)
            {
                if (t.State.HasFlag(EBlacklistStateType.JwtToken))
                {
                    return t.State.HasFlag(EBlacklistStateType.Blocked);
                }
            }

            return false;
        }

        public async Task<BlacklistCacheItem> BlockTokenAsync(EasyPrincipal user, string key)
        {
            var item = new BlacklistCacheItem(key)
            {
                Created = DateTime.Now,
                State = EBlacklistStateType.JwtToken | EBlacklistStateType.Blocked,
                Username = user.Username
            };

            await this.cache.SetObjectAsync(item);

            return item;
        }
    }

    public class BlacklistCacheItem : ICacheable
    {
        public BlacklistCacheItem()
        {
        }

        public BlacklistCacheItem(string id)
        {
            this.Id = id;
        }

        public string Key => $"security:blacklist#{this.Id}";

        public string Username { get; set; }

        public string Description { get; set; }

        public EBlacklistStateType State { get; set; }

        public string Id { get; set; }

        public DateTime Created { get; set; }
    }

    public enum EBlacklistStateType
    {
        Undefined = 0,
        JwtToken = 1,

        Blocked = 256,
        Expires = 512
    }
}
