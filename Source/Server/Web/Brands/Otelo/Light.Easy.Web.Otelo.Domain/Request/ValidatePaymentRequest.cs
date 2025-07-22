namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Security;
    using System.Collections.Generic;
    using System.Net;

    public class ValidatePaymentRequest : OteloBaseRequest
    {
        public ValidatePaymentRequest(OperationContext context)
            : base(context)
        {
            this.Url = $"/payment/validate?channel={OteloBaseRequest.Channel}";
            this.Method = System.Net.Http.HttpMethod.Post;
            var p = context.Model as Model.Validation.Payment;

            this.SuccessCodes = new List<int>()
            {
                (int)HttpStatusCode.OK,
                (int)HttpStatusCode.NoContent
            };

            p.TariffIdentifier = int.Parse(ContainerContext.Current.Configuration.GetProperty(Constants.ConfigurationProperties.DefaultTariff));

            this.Model = p;
        }
    }
}
