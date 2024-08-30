namespace Light.Easy.Osf.Domain.ServicePin
{
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Osf.Domain.Common.Interfaces;

    public class CanResponse : ContainsErrorBase
    {
        public string Status { get; set; }
    }
}
