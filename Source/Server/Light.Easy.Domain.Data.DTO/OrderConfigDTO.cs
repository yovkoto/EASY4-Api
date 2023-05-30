using Light.Easy.Domain.Common.Enums;
using Light.Easy.Domain.Shared.Models;

namespace Light.Easy.Domain.Data.DTO
{
    public class OrderConfigDTO
    {
        public string Msisdn { get; set; }

        public string Imei { get; set; }

        public string ActivationCode { get; set; }

        public ERequiredHomeNumber RequiredCallNumberOnOrOff { get; set; }

        public Tel TequiredCallNumber { get; set; }
    }
}
