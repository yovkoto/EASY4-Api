namespace Light.Easy.Osf.Domain.ServicePin
{
    using Light.Easy.Domain.Common.Models;

    /// <summary>
    /// The response after validation.
    /// </summary>
    public class ServicePinValidateResponse : ContainsErrorBase
    {
        public bool Verified { get; set; }

        public int? NumberOfTriesLeft {  get; set; } 
    }
}
