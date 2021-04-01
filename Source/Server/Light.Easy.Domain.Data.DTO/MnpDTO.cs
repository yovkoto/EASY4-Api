namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;

    public class MnpDTO : Mnp
    {
        public CustomerDTO customer { get; set; }

        public string network { get; set; }

        public string provider { get; set; }

        public string customerNumber { get; set; }

        public string toBePorted { get; set; }

        public bool portingConsent { get; set; }

        public EPortationType type { get; set; }
    }
}
