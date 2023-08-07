namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;
    using Light.Easy.Web.Otelo.Domain.Model.Document;

    public class DocumentRequest : OteloBaseRequest
    {
        public DocumentRequest(OperationContext context)
            : base(context)
        {
            var data = this.Operation.Model as Document;
            this.AuthRequired = true;

            if (data.orderType == EOrderType.preactive)
            {
                this.AuthRequired = false;
                this.Url = $"/preactive-card/{data.login.Username}/activation/{data.processId}/documents?channel={OteloBaseRequest.Channel}";
            }
            else if (data.orderType == EOrderType.mnp)
            {
                this.AuthRequired = false;
                this.Url = $"/product-order-mnp/{data.processId}/documents?channel={OteloBaseRequest.Channel}";
            }
            else if (data.orderType == EOrderType.belatedMnp)
            {
                this.Url = $"/customers/{data.login.Username}/belated-porting/{data.processId}/documents?channel={OteloBaseRequest.Channel}";
            }
            else if (data.orderType == EOrderType.updateContract)
            {
                this.Url = $"/customers/{data.login.Username}/booked-products/tariff/{data.processId}/documents?channel={OteloBaseRequest.Channel}";
            }
            else if (data.orderType == EOrderType.service)
            {
                this.Url = $"/customers/{data.login.Username}/booked-products/tariffoption/{data.processId}/documents?channel={OteloBaseRequest.Channel}";
            }
            else if (data.orderType == EOrderType.serviceCancel)
            {
                this.Url = $"/customers/{data.login.Username}/booked-products/tariffoption/cancel/{data.processId}/documents?channel={OteloBaseRequest.Channel}";
            }

            // this.model = data;
            this.Method = System.Net.Http.HttpMethod.Get;
        }
    }
}
