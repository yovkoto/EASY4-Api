namespace Light.Easy.Web.Otelo.Domain.Model
{
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Data.DTO;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Linq;

    public class MnpProviders
    {
        public class MnpProviderItem
        {
            [JsonProperty("brand_name")]
            public string BrandName { get; set; }

            [JsonProperty("provider_key")]
            public string ProviderKey { get; set; }

            [JsonProperty("provider_code")]
            public string ProviderCode { get; set; }

            [JsonProperty("contract_partner")]
            public string ContractPartner { get; set; }

            [JsonProperty("available_for_porting")]
            public bool AvailableForPorting { get; set; }

            [JsonProperty("network_keys")]
            public List<string> Networks { get; set; }

            [JsonProperty("related_tariffs")]
            public List<int> RelatedTariffs { get; set; }
        }

        public List<MnpProviderItem> Providers { get; set; }

        public MnpProviderDTO ToDTO()
        {
            MnpProviderDTO d = new MnpProviderDTO()
            {
                Id = ContainerContext.Current.Configuration.AppKey,
                Networks = new List<MnpNetwork>()
            };

            if (this.Providers != null)
            {
                foreach (var p in this.Providers)
                {
                    foreach (var n in p.Networks)
                    {
                        var network = d.Networks.Where(x => x.Id == n).FirstOrDefault();

                        if (network == null)
                        {
                            network = new MnpNetwork()
                            {
                                Id = n,
                                Name = n,
                                Providers = new List<MnpProvider>()
                            };

                            d.Networks.Add(network);
                        }

                        if (network.Providers.FirstOrDefault(x => x.Id == p.ProviderKey) == null)
                        {
                            network.Providers.Add(new MnpProvider()
                            {
                                Id = p.ProviderKey,
                                Name = p.BrandName
                            });
                        }
                    }
                }
            }

            return d;
        }
    }
}
