namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;
    using Light.Easy.Web.Otelo.Domain.Model.Document;


    public class DocumentRequest : OteloBaseRequest
    {
        public DocumentRequest(OperationContext context) : base(context)
        {
            var data = this.operation.model as Document;

            if (data.orderType == EOrderType.preactive)
            {
                this.authRequired = false;
                this.url = $"/preactive-card/{data.login.username}/activation/{data.processId}/documents?channel={OteloBaseRequest.Channel}";
            }
            else if (data.orderType == EOrderType.mnp)
            {
                this.authRequired = false;
                this.url = $"/product-order-mnp/{data.processId}/documents?channel={OteloBaseRequest.Channel}";
            }
            else if (data.orderType == EOrderType.belatedMnp)
                this.url = $"/customers/$msisdn/belated-porting/{data.processId}/documents?channel={OteloBaseRequest.Channel}";
            else if (data.orderType == EOrderType.updateContract)
                this.url = $"/customers/{data.login.username}/booked-products/tariff/{data.processId}/documents?channel={OteloBaseRequest.Channel}";
            else if (data.orderType == EOrderType.service)
                this.url = $"/customers/{data.login.username}/booked-products/tariffoption/{data.processId}/documents?channel={OteloBaseRequest.Channel}";

            //this.model = data;
            this.method = System.Net.Http.HttpMethod.Get;
        }
    }
}
