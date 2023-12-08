namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using Core.Storage.Azure.BusinessLogic;
    using Core.Storage.Azure.Domain;
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cache.Redis;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Consent;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Light.Easy.Web.Otelo.Domain.Request;
    using Light.Easy.Web.Otelo.Domain.Response;
    using Microsoft.Extensions.Options;
    using System.IO;
    using System.Runtime.Serialization.Formatters.Binary;

    public class BrandCache : ICacheable
    {
        private readonly IOptionsMonitor<StaticOteloGlobal> monitorSettings;
        private readonly IBrandApiService brandApiService;
        private readonly ICache cache;
        private readonly IStorageService storageService;

        private OteloBrandCacheDTO OteloInitialResponses { get; set; }

        public BrandCache(
            IOptionsMonitor<StaticOteloGlobal> monitorSettings,
            IBrandApiService brandApiService,
            ICache cache,
            IStorageService storageService)
        {
            this.monitorSettings = monitorSettings;
            this.brandApiService = brandApiService;
            this.cache = cache;
            this.storageService = storageService;
            this.Init().GetAwaiter().GetResult();
        }

        public string Key => $"{ContainerContext.Current.Configuration.AppKey}:".GlobalClean();

        public OteloBrandCacheDTO Data
        {
            get
            {
                if (this.OteloInitialResponses == null)
                {
                    this.Load().Wait();
                }

                return this.OteloInitialResponses;
            }
        }

        private async Task Init()
        {
            var data = await this.cache.GetObjectAsync<OteloBrandCacheDTO>(this.Key);

            if (data == null)
            {
                await this.Load();
            }
        }

        private async Task<OteloBrandCacheDTO> Load()
        {
            bool turnOnStaticOteloData = this.monitorSettings.CurrentValue.TurnOnStaticData;
            if (turnOnStaticOteloData)
            {
                BaseBlobResponse oteloStaticResponse = await this.storageService.GetByName(Constants.BlobContainerNames.OteloGlobal, Constants.BlobContainerNames.OteloGlobal);
                return Deserialize<OteloBrandCacheDTO>(oteloStaticResponse.Data);
            }

            OteloInitialResponses = new OteloBrandCacheDTO();

            var dummy = new OperationContext()
            {
                Id = Guid.NewGuid(),
                Principal = EasyPrincipal.GetSystem()
            };

            var single = await this.brandApiService
                .RunAsync<TopupSingleResponse, TopupSingleDTO>(new BrandTopupSingleRequest(dummy));

            if (single.Ok)
            {
                OteloInitialResponses.Topup = new TopupDTO() { Single = single.Data };
            }

            var mnp = await this.brandApiService
                .RunAsync<MnpProvidersResponse, MnpProviders>(new MnpProvidersRequest(dummy));

            if (mnp.Ok)
            {
                this.OteloInitialResponses.MnpProviders = mnp.Data.ToDTO();
            }

            var con = this.brandApiService.Run<ConsentsResponse, ConsentsModel>(new ConsentsRequest(dummy));

            if (con.Ok)
            {
                OteloInitialResponses.Consents = con.Data;
            }

            var reqPUC = new OperationContext()
            {
                Id = Guid.NewGuid(),
                Principal = EasyPrincipal.GetSystem(),
                Model = new Portfolio()
                {
                    Market = EMarket.PUC
                }
            };

            var reqPUA = new OperationContext()
            {
                Id = Guid.NewGuid(),
                Principal = EasyPrincipal.GetSystem(),
                Model = new Portfolio()
                {
                    Market = EMarket.PUA
                }
            };

            var resPUC = this.brandApiService.Run<BookableProductsResponse, BookableProducts>(new BookableProductsRequest(reqPUC));
            var resPUA = this.brandApiService.Run<BookableProductsResponse, BookableProducts>(new BookableProductsRequest(reqPUA));

            if (resPUA.Ok && resPUA.Data != null)
            {
                OteloInitialResponses.TarifsPUA = resPUA.Data;
            }

            if (resPUC.Ok && resPUC.Data != null)
            {
                OteloInitialResponses.TarifsPUC = resPUA.Data;
            }

            await this.cache.SetObjectAsync(Key, OteloInitialResponses, (int)(DateTime.Today.AddHours(24) - DateTime.Now).TotalMinutes);

            return OteloInitialResponses;
        }

        private static T Deserialize<T>(byte[] byteArray)
            where T : class
        {
            using MemoryStream memoryStream = new MemoryStream(byteArray);
            BinaryFormatter formatter = new BinaryFormatter();
            return formatter.Deserialize(memoryStream) as T;
        }
    }

    public class OteloBrandCacheDTO : BrandCacheDTO
    {
        public TopupDTO Topup { get; set; }

        public MnpProviderDTO MnpProviders { get; set; }

        public ConsentsModel Consents { get; set; }

        public BookableProducts TarifsPUC { get; set; }

        public BookableProducts TarifsPUA { get; set; }

        //public List<BookableProducts> TarifsALL
        //{
        //    get
        //    {
        //        List<BookableProducts> res = new List<BookableProducts>();

        //        if (TarifsPUA != null)
        //            foreach (var t in TarifsPUA)
        //            {
        //                t.Value.Market = EMarket.PUA;
        //                t.Value.id = int.Parse(t.Key);
        //                res.Add(t.Value);
        //            }

        //        if (TarifsPUC != null)
        //            foreach (var t in TarifsPUC)
        //            {
        //                t.Value.Market = EMarket.PUC;
        //                t.Value.id = int.Parse(t.Key);
        //                res.Add(t.Value);
        //            }

        //        return res;
        //    }
        //}
    }

    public class StaticOteloGlobal
    {
        public bool TurnOnStaticData { get; set; }
    }
}
