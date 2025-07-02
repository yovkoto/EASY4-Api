namespace Light.Easy.Osf.Domain.PcatEx
{
    using Light.Easy.Osf.Domain.Base;

    public class PcatExVersionRequestModel : BaseOsfRequestModel
    {
        public string osfChannel { get; set; }

        public bool External { get; set; }
    }
}
