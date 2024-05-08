namespace Light.Easy.Web.EPM.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Light.Easy.Web.EPM.Domain;

    public class ContainerCache
    {
        private readonly IBrandService brandService;
        private readonly ICache cache;

        public ContainerCache(
            IBrandService brandService,
            ICache cache)
        {
            this.brandService = brandService;

            this.cache = cache;

            // not sure why was it missing.
            this.Init().Wait();
        }

        public EpmCache Data { get; private set; }

        public string Key => $"{ContainerContext.Current.Configuration.AppKey}:".GlobalClean();

        public async Task Init()
        {
            this.Data = await this.cache.GetObjectAsync<EpmCache>(this.Key);

            if (this.Data == null)
            {
                await this.Load();
            }
        }

        public async Task Update(Action<EpmCache> apply)
        {
            if (this.Data == null)
            {
                this.Data = await this.cache.GetObjectAsync<EpmCache>(this.Key);
                this.Data ??= new EpmCache();
            }

            apply?.Invoke(this.Data);

            await this.cache.SetObjectAsync(this.Key, this.Data);
        }

        private async Task Load()
        {
            this.Data = new EpmCache
            {
                Brands = await this.brandService.Export()
            };

            await this.cache.SetObjectAsync(this.Key, this.Data);
        }
    }
}
