namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;

    public class ActivationConfirmRequest : OteloBaseRequest
    {
        public ActivationConfirmRequest(OperationContext context) : base(context)
        {
            var data = this.operation.model as OrderConfirm;
            this.url = $"/preactive-card/{data.msisdn}/activation/{data.processId}/confirm?channel={OteloBaseRequest.Channel}";
            this.method = System.Net.Http.HttpMethod.Post;
            this.model = data;
        }
    }
}
