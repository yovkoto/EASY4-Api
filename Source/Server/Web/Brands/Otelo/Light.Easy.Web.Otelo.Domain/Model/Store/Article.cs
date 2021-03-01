using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Store
{
    public class Article
    {
        [JsonProperty("article_number")]
        public string articleNumber { get; set; }
    }

}
