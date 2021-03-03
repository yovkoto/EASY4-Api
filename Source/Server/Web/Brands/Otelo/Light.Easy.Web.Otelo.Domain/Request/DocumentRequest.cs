namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;


    public class DocumentRequest : OteloBaseRequest
    {
        public DocumentRequest(OperationContext context) : base(context)
        {
            var data = this.operation.model as OrderConfirm;

            if(data.orderType == EOrderType.preactive)
                this.url = $"/preactive-card/{data.msisdn}/activation/{data.processId}/documents?channel={OteloBaseRequest.Channel}";

            this.model = data;
            this.method = System.Net.Http.HttpMethod.Post;
        }
    }
}
