namespace Light.Easy.Web.Cable.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Cable.Domain.Model;

    public class AddressResponse : CableBaseResponse, IApiResponse<ServiceAddresses>
    {
        //public List<Address> data { get; set; }
        public new ServiceAddresses data { get; set; }
    }
}
