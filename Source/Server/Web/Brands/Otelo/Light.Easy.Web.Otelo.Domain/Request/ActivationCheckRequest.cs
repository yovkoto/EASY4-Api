namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;

    public class ActivationCheckRequest : OteloBaseRequest
    {
        public ActivationCheckRequest(OperationContext context)
            : base(context)
        {
            ActivationCheck model = this.Operation.Model as ActivationCheck;
            this.Url = $"/preactive-card/{model.msisdn}/activation/check?channel={OteloBaseRequest.Channel}";
            this.Method = System.Net.Http.HttpMethod.Post;
            this.Model = new ActivationCheckRemote() { Code = model.Code };
        }
    }
}
