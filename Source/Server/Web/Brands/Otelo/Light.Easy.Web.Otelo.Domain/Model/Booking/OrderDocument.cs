using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Booking
{
    public class OrderDocument
    {
        public string document { get; set;}

        [JsonProperty("content_type")]
        public string contentType { get; set; }
    }
}
