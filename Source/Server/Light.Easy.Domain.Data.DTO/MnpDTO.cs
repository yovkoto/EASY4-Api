namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;

    public class MnpDTO : Mnp
    {
        public CustomerDTO Customer { get; set; }

        public string Network { get; set; }

        public string Provider { get; set; }

        public string CustomerNumber { get; set; }

        public string ToBePorted { get; set; }

        public bool PortingConsent { get; set; }

        public EPortationType Type { get; set; }
    }
}
