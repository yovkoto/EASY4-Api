using Light.Easy.Brand.Abstractions;
using Light.Easy.Web.Otelo.Domain.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Response
{
    public class PortfolioResponse : OteloBaseResponse, IApiResponse<IEnumerable<Tariff>>
    {
        [JsonProperty("bookable_tariffs")]
        public IEnumerable<Tariff> bookableTariffs { get; set; }
    }
}
