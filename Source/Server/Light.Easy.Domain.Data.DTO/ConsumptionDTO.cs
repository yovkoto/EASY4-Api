using Light.Easy.Domain.Data.DTO.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Data.DTO
{
    public class ConsumptionDTO : BaseModel<string>
    {
        public ConsumptionItem sms { get; set; }

        public ConsumptionItem voice { get; set; }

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
