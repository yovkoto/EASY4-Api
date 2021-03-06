namespace Light.Easy.Web.Cable.Domain.Request
{
    using Light.Easy.Domain.Security;

    public class AddressRequest : CableBaseRequest
    {
        public AddressRequest(OperationContext context)
        {
            var model = context.model as Easy.Domain.Shared.Models.Address;
            this.operation = context;
            this.url = $"/serviceaddresses?zipcode={model.zip}&street={model.street}&houseNumber={model.nr}&city={model.city}";
        }
    }
}
