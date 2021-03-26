namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;

    public class ValidatePaymentRequest : OteloBaseRequest
    {
        public ValidatePaymentRequest(OperationContext context) : base(context)
        {
            this.url = $"/address/validate?channel={OteloBaseRequest.Channel}";
            this.method = System.Net.Http.HttpMethod.Post;
            this.model = context.model as Model.Validation.Payment;
        }
    }
}
