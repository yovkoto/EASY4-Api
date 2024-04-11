namespace Light.Easy.Cable.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cable.Domain.Model;

    public class AddressResponse : CableBaseResponse, IApiResponse<ServiceAddresses>
    {
        // public List<Address> data { get; set; }
        public new ServiceAddresses Data { get; set; }
    }
}
