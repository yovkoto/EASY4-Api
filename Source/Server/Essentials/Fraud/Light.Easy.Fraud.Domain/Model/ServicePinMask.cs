namespace Light.Easy.Fraud.Domain.Model
{
    using Light.Easy.Domain.Common.Models;

    public class ServicePinMask : ContainsErrorBase
    {
        public int[] Indices { get; set; }
    }
}
