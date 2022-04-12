namespace Light.Easy.Cable.Domain.Request
{
    using Light.Easy.Domain.Security;

    public class AddressRequest : CableBaseRequest
    {
        public AddressRequest(OperationContextTyped<Easy.Domain.Shared.Models.Address> context)
        {
            var model = context.model;
            this.Operation = context;
            this.Url = $"/serviceaddresses?zipcode={model.Zip}&street={model.Street}&houseNumber={model.Nr}&city={model.City}";
            if (model.HouseNumberExtra != null)
            {
                //https://lightds.atlassian.net/browse/EO-1177
                this.Url = this.Url + "&houseNumberExtra=" + model.HouseNumberExtra;
            }
        }
    }
}
