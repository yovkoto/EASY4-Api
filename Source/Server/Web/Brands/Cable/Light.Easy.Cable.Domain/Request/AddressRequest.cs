namespace Light.Easy.Cable.Domain.Request
{
    using Light.Easy.Domain.Security;

    public class AddressRequest : CableBaseRequest
    {
        public AddressRequest(OperationContextTyped<Easy.Domain.Shared.Models.Address> context)
        {
            var model = context.GetModel();
            this.Operation = context;
            this.Url = $"/serviceaddresses?zipcode={model.Zip}&street={model.Street}&houseNumber={model.Nr}&city={model.City}";
            if (!string.IsNullOrEmpty(model.Nre))
            {
                // https://lightds.atlassian.net/browse/EO-1177
                this.Url = this.Url + "&houseNumberExtra=" + model.Nre;
            }

            if (!string.IsNullOrEmpty(model.District))
            {
                this.Url = this.Url + "&district=" + model.District;
            }
        }
    }
}
