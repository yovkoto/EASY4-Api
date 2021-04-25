namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;

    public class ValidatePaymentRequest : OteloBaseRequest
    {
        public ValidatePaymentRequest(OperationContext context) : base(context)
        {
            this.Url = $"/address/validate?channel={OteloBaseRequest.Channel}";
            this.Method = System.Net.Http.HttpMethod.Post;
            this.Model = context.Model as Model.Validation.Payment;
        }
    }
}
