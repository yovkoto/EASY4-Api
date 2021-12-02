namespace Light.Easy.Osf.Domain.PcatEx
{
    using Light.Easy.Osf.Domain.Common.Interfaces;

    public class PcatExVersionRequestModel : IOsfRequestModel
    {
        public string correlationId { get; set; }

        public string originator { get; set; }

        public string osfChannel { get; set; }

        public bool External { get; set; }
        // public string lineOfBusiness { get; set; }????? missing
    }
}
