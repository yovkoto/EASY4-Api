namespace Light.Easy.Cable.Domain.Request
{
    public class MnpRequest : CableBaseRequest
    {
        public MnpRequest()
        {
            this.Url = $"/numberportingcarriers";
        }
    }
}
