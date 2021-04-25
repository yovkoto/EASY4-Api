namespace Light.Easy.Cable.Domain.Request
{
    using Light.Easy.Domain.Security;

    public class AddressRequest : CableBaseRequest
    {
        public AddressRequest(OperationContext context)
        {
            var model = context.Model as Easy.Domain.Shared.Models.Address;
            this.Operation = context;
            this.Url = $"/serviceaddresses?zipcode={model.zip}&street={model.street}&houseNumber={model.nr}&city={model.city}";
        }
    }
}
