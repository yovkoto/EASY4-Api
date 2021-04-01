using Light.Easy.Domain.Common.Interfaces;
using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Shared.Context;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Light.Easy.Web.Otelo.Domain.Model
{
    public class MnpProviders  
    {
        public class MnpProviderItem
        { 
            [JsonProperty("provider_key")]
            public string providerKey { get; set; }

            [JsonProperty("contract_partner")]
            public string contractPartner { get; set; }

            [JsonProperty("available_for_porting")]
            public bool availableForPorting { get; set; }

            [JsonProperty("network_keys")]
            public List<string> networks { get; set; }

            [JsonProperty("related_tariffs")]
            public List<int> relatedTariffs { get; set; }
        }

        public List<MnpProviderItem> providers { get; set; }

        public MnpProviderDTO ToDTO() {
            MnpProviderDTO d = new MnpProviderDTO() {
                id = ContainerContext.Current.Configuration.AppKey,
                networks = new List<MnpNetwork>()
            };

            if (this.providers != null)
                foreach (var p in providers)
                {
                    foreach (var n in p.networks)
                    {
                        var network = d.networks.Where(x => x.id == n).FirstOrDefault();

                        if (network == null)
                        {
                            network = new MnpNetwork() {
                                id = n,
                                providers = new List<MnpProvider>()
                            };

                            d.networks.Add(network);
                        }

                        network.providers.Add(new MnpProvider() { 
                            id = p.providerKey,
                            name = p.contractPartner
                        });
                    }
                }

            return d;
        }
    }
}
