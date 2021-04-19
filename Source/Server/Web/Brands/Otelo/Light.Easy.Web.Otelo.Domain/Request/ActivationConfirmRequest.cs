namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;

    public class ActivationConfirmRequest : OteloBaseRequest
    {
        public ActivationConfirmRequest(OperationContext context) : base(context)
        {
            var data = this.operation.model as OrderConfirm;

            if (data.activationType == Easy.Domain.Common.Enums.EActivationType.portDefault)
            {
                this.url = $"/product-order-mnp/{data.processId}/confirm?channel={OteloBaseRequest.Channel}";
            }
            else if (data.activationType == Easy.Domain.Common.Enums.EActivationType.updateContract)
            {
                this.method = System.Net.Http.HttpMethod.Post;
                this.authRequired = true;
                this.url = $"/customers/{data.msisdn}/booked-products/tariff/{data.processId}/confirm?channel={OteloBaseRequest.Channel}";
            }
            else if (data.activationType == Easy.Domain.Common.Enums.EActivationType.bookService)
            {
                this.authRequired = true;
                data.consent = null;
                this.url = $"/customers/{data.msisdn}/booked-products/tariffoption/{data.processId}/confirm?channel={OteloBaseRequest.Channel}";
            }
            else
            {
                this.url = $"/preactive-card/{data.msisdn}/activation/{data.processId}/confirm?channel={OteloBaseRequest.Channel}";
            }

            this.method = System.Net.Http.HttpMethod.Post;
            this.model = data;
        }
    }
}
