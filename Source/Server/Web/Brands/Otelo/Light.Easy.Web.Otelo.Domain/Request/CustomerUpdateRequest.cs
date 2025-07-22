namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;
    using System.Net.Http;

    public class CustomerUpdateRequest : OteloBaseRequest
    {
        private string RetailerId;

        public CustomerUpdateRequest(OperationContext context)
            : base(context)
        {
            Model.Customer.Customer data = this.Operation.Model as Model.Customer.Customer;
            this.RetailerId = context.Principal.VoId;
            this.Method = HttpMethod.Put;
            this.Model = data;
            this.Url = $"/customers/{data.Contract.Msisdn}/tariffoptions?channel={OteloBaseRequest.Channel}&retailerId={this.RetailerId}";
        }
    }
}
