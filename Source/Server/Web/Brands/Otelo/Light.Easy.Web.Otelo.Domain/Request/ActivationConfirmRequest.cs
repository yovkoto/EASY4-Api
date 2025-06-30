namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;
    using System.Collections.Generic;
    using System.Net;

    public class ActivationConfirmRequest : OteloBaseRequest
    {
        public ActivationConfirmRequest(OperationContext context)
            : base(context)
        {
            var data = this.Operation.Model as OrderConfirm;

            if (data.ActivationType == Easy.Domain.Common.Enums.EActivationType.portDefault)
            {
                this.Url = $"/product-order-mnp/{data.ProcessId}/confirm?channel={OteloBaseRequest.Channel}";
            }
            else if (data.ActivationType == Easy.Domain.Common.Enums.EActivationType.updateContract)
            {
                this.Method = System.Net.Http.HttpMethod.Post;
                this.AuthRequired = true;
                this.Url = $"/customers/{data.Msisdn}/booked-products/tariff/{data.ProcessId}/confirm?channel={OteloBaseRequest.Channel}";
            }
            else if (data.ActivationType == Easy.Domain.Common.Enums.EActivationType.bookService)
            {
                this.AuthRequired = true;
                data.Consent = null;
                this.SuccessCodes = new List<int> { (int)HttpStatusCode.NoContent };
                this.Url = $"/customers/{data.Msisdn}/booked-products/tariffoption/{data.ProcessId}/confirm?channel={OteloBaseRequest.Channel}";
            }
            else if (data.ActivationType == Easy.Domain.Common.Enums.EActivationType.removeService)
            {
                this.AuthRequired = true;
                data.Consent = null;
                this.SuccessCodes = new List<int> { (int)HttpStatusCode.NoContent };
                this.Url = $"/customers/{data.Msisdn}/booked-products/tariffoption/cancel/{data.ProcessId}/confirm?channel={OteloBaseRequest.Channel}";
            }
            else if (data.ActivationType == Easy.Domain.Common.Enums.EActivationType.belatedPorting)
            {
                this.AuthRequired = true;
                data.Consent = null;
                this.Url = $"/customers/{data.Msisdn}/belated-porting/{data.ProcessId}/confirm?channel={OteloBaseRequest.Channel}";
            }
            else
            {
                this.Url = $"/preactive-card/{data.Msisdn}/activation/{data.ProcessId}/confirm?channel={OteloBaseRequest.Channel}";
            }

            this.Method = System.Net.Http.HttpMethod.Post;

            this.Model = data;
        }
    }
}
