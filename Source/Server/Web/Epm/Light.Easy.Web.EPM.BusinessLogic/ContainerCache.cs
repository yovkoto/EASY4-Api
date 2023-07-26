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

        public EpmCacheDTO Data { get; private set; }

        public ContainerCache(
            IBrandService brandService,
            ICache cache)
        {
            this.brandService = brandService;

            this.cache = cache;
        }

        public string Key
        {
            get { return $"{ContainerContext.Current.Configuration.AppKey}:".GlobalClean(); }
        }

        public async Task Init()
        {
            this.Data = await this.cache.GetObjectAsync<EpmCacheDTO>(this.Key);

            if (this.Data == null)
            {
                await this.Load();
            }
        }

        async Task Load()
        {
            this.Data = new EpmCacheDTO();

            this.Data.Brands = await this.brandService.Export();

            await this.cache.SetObjectAsync(this.Key, this.Data);
        }

        public async Task Update(Action<EpmCacheDTO> apply)
        {
            if (this.Data == null)
            {
                this.Data = await this.cache.GetObjectAsync<EpmCacheDTO>(this.Key);

                if (this.Data == null)
                {
                    this.Data = new EpmCacheDTO();
                }
            }

            apply?.Invoke(this.Data);

            await this.cache.SetObjectAsync(this.Key, this.Data);
        }
    }

    public class EpmCacheDTO
    {
        public List<BrandEPM> Brands { get; set; }
    }
}
