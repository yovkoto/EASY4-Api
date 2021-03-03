namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;

    public class ActivationCheckRequest : OteloBaseRequest
    {
        public ActivationCheckRequest(OperationContext context) : base(context)
        {
            ActivationCheck model = this.operation.model as ActivationCheck;
            this.url = $"/preactive-card/{model.msisdn}/activation/check?channel={OteloBaseRequest.Channel}";
            this.method = System.Net.Http.HttpMethod.Post;
            this.model = new ActivationCheckRemote() { code = model.code};
        }
    }
}
