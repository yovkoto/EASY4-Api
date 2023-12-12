namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cache.Redis;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Consent;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Light.Easy.Web.Otelo.Domain.Request;
    using Light.Easy.Web.Otelo.Domain.Response;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;

    public class BrandCache : ICacheable
    {
        private readonly IOptionsMonitor<StaticOteloGlobal> monitorSettings;
        private readonly IBrandApiService brandApiService;
        private readonly ICache cache;
        private readonly IStorageService storageService;
        private readonly EasyContainer storageBase = ContainerContext.Current.Configuration.Global.Containers.First(connection => connection.Key == Easy.Domain.Common.Constants.Containers.Storage);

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
                bool turnOnStaticOteloData = this.monitorSettings.CurrentValue.TurnOnStaticData;
                if (turnOnStaticOteloData)
                {
                    this.GetOteloGlobalStatic().Wait();
                }
                else if (this.OteloInitialResponses == null)
                {
                    this.Load().Wait();
                }

                return this.OteloInitialResponses;
            }
        }

        private async Task Init()
        {
            OteloBrandCacheDTO data = await this.cache.GetObjectAsync<OteloBrandCacheDTO>(this.Key);

            bool turnOnStaticOteloData = this.monitorSettings.CurrentValue.TurnOnStaticData;
            if (turnOnStaticOteloData)
            {
                await this.GetOteloGlobalStatic();
            }
            else if (data == null)
            {
                await this.Load();
            }
        }

        private async Task<OteloBrandCacheDTO> GetOteloGlobalStatic()
        {
            // https://lightds.atlassian.net/browse/EPS-1024
            NetResult res = NetHelper.Run(new NetRequest()
            {
                Method = HttpMethod.Get,
                Url = $"{this.storageBase.Url}/document/otelo/global",
                Headers = new Dictionary<string, string>
                    {
                        {
                            Easy.Domain.Common.Constants.HttpHeaders.Authorization,
                            $"{Easy.Domain.Common.Constants.AuthTypes.Bearer} {EasyPrincipal.GetSystem().GetToken()}"
                        }
                    },
            });

            BaseBlobResponse oteloResponse = JsonConvert.DeserializeObject<BaseBlobResponse>(res.Raw);
            using MemoryStream stream = new MemoryStream(oteloResponse.Data);
            using StreamReader reader = new StreamReader(stream);
            string jsonString = await reader.ReadToEndAsync();
            this.OteloInitialResponses = JsonConvert.DeserializeObject<OteloBrandCacheDTO>(jsonString);
            return this.OteloInitialResponses;
        }

        private async Task<OteloBrandCacheDTO> Load()
        {
            this.OteloInitialResponses = new OteloBrandCacheDTO();

            var dummy = new OperationContext()
            {
                Id = Guid.NewGuid(),
                Principal = EasyPrincipal.GetSystem()
            };

            var single = await this.brandApiService
                .RunAsync<TopupSingleResponse, TopupSingleDTO>(new BrandTopupSingleRequest(dummy));

            if (single.Ok)
            {
                this.OteloInitialResponses.Topup = new TopupDTO() { Single = single.Data };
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
                this.OteloInitialResponses.Consents = con.Data;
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
                this.OteloInitialResponses.TarifsPUA = resPUA.Data;
            }

            if (resPUC.Ok && resPUC.Data != null)
            {
                this.OteloInitialResponses.TarifsPUC = resPUA.Data;
            }

            var reqPromotions = new OperationContext()
            {
                Id = Guid.NewGuid(),
                Principal = EasyPrincipal.GetSystem(),
                Model = new Portfolio() { Market = EMarket.PUC, }
            };

            var resPromotions = this.brandApiService.Run<PromotionsResponse, List>(new PromotionsRequest(reqPromotions));

            if (resPromotions.Ok)
            {
                this.OteloInitialResponses.Promotions = resPromotions.Data;
            }

            await this.cache.SetObjectAsync(this.Key, this.OteloInitialResponses, (int)(DateTime.Today.AddHours(24) - DateTime.Now).TotalMinutes);

            return this.OteloInitialResponses;
        }
    }

    public class OteloBrandCacheDTO : BrandCacheDTO
    {
        public TopupDTO Topup { get; set; }

        public MnpProviderDTO MnpProviders { get; set; }

        public ConsentsModel Consents { get; set; }

        public BookableProducts TarifsPUC { get; set; }

        public BookableProducts TarifsPUA { get; set; }

        public List Promotions { get; set; }

        // public List<BookableProducts> TarifsALL
        // {
        //    get
        //    {
        //        List<BookableProducts> res = new List<BookableProducts>();

        // if (TarifsPUA != null)
        //            foreach (var t in TarifsPUA)
        //            {
        //                t.Value.Market = EMarket.PUA;
        //                t.Value.id = int.Parse(t.Key);
        //                res.Add(t.Value);
        //            }

        // if (TarifsPUC != null)
        //            foreach (var t in TarifsPUC)
        //            {
        //                t.Value.Market = EMarket.PUC;
        //                t.Value.id = int.Parse(t.Key);
        //                res.Add(t.Value);
        //            }

        // return res;
        //    }
        // }
    }

    public class StaticOteloGlobal
    {
        public bool TurnOnStaticData { get; set; }
    }
}
