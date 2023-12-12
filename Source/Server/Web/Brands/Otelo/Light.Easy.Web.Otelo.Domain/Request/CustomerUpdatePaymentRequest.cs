namespace Light.Easy.Web.Otelo.Domain.Request
{
    using System.Net.Http;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;

    public class CustomerUpdatePaymentRequest : OteloBaseRequest
    {
        private string retailerId;

        public CustomerUpdatePaymentRequest(OperationContext context)
            : base(context)
        {
            CustomerUpdatePayment data = this.Operation.Model as CustomerUpdatePayment;
            this.retailerId = context.Principal.VoId;
            this.Method = HttpMethod.Put;
            this.Model = data;
            this.Url = $"/customers/{context.ClientContext.ClientId}/tariffoptions?channel={OteloBaseRequest.Channel}&retailerId={this.retailerId}";
        }
    }
}
