namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;

    public class CustomerUpdatePhoneRequest : OteloBaseRequest
    {
        /// <summary>
        /// Will get or update the EmailValidation
        /// </summary>
        /// <param name="context"></param>
        /// <param name="update">If true an update will be exec uted</param>
        public CustomerUpdatePhoneRequest(OperationContext context)
            : base(context)
        {
            CustomerUpdatePhone data = this.Operation.Model as CustomerUpdatePhone;

            this.Url = $"/customers/{context.ClientContext.ClientId}/phone?channel={OteloBaseRequest.Channel}";
            this.Method = System.Net.Http.HttpMethod.Put;
            this.Model = data;
            this.AuthRequired = true;
        }
    }
}
