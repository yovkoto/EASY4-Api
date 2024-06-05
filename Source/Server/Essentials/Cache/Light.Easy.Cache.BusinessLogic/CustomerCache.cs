namespace Light.Easy.Cache.BusinessLogic
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Models.DTO.Booking;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Will containe.
    /// </summary>
    public class CustomerCacheService : ICacheable
    {
        private readonly ICache cache;
        private readonly string voId;
        private readonly string username;
        private readonly string brand;

        public CustomerCacheService(ICache cache)
        {
            this.cache = cache;
        }

        public CustomerCacheService(
            ICache cache,
            string brand,
            string voId,
            string username)
            : this(cache)
        {
            this.voId = voId;

            this.brand = brand;

            this.username = MsisdnHelper.ToGermanMsisdn(username);
        }

        public ProcessDTO Process { get; set; }

        public string Key => $"{this.brand}:customer#{this.voId}:{this.username}";

        public async Task SetAsync(ProcessDTO process) => await this.cache.SetObjectAsync(this.Key, process, Defaults.CustomerCacheLifetime);

        public async Task<ProcessDTO> GetAsync() => await this.cache.GetObjectAsync<ProcessDTO>(this.Key);
    }
}
