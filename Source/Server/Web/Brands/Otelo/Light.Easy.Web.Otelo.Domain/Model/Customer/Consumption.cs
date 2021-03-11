using Light.Easy.Domain.Common.Interfaces;
using Light.Easy.Domain.Data.DTO.Base;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    public class Consumption : BaseModel<string>, IContainsError
    {
        public ConsumptionItem sms { get; set; }

        public ConsumptionItem voice { get; set; }

        [JsonProperty("sms_and_voice")]
        public ConsumptionItem smsAndVoice { get; set; }

        public ConsumptionItem data { get; set; }
    }

    public class ConsumptionItem
    {
        public double consumed { get; set; }

        public double remaining { get; set; }

        public double total { get; set; }

        public string unit { get; set; }

        public string expirationDate { get; set; }
    }
}
