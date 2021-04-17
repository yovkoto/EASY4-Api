namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;

    public class ActivationInitiateRequest : OrderRequest
    {
        public ActivationInitiateRequest(OperationContext context, 
            BrandDTO epmPortfolio,
            CustomerDTO customer) : base(context, epmPortfolio, customer)
        {
            var data = this.operation.model as OrderDTO;

            this.method = System.Net.Http.HttpMethod.Post;

            if (data.activationType == Easy.Domain.Common.Enums.EActivationType.actDefault)
            {
                this.authRequired = false;

                ((Order)this.model).preactiveAuthentication = new ActivationCheckRemote()
                {
                    code = data.config.activationCode
                };

                this.url = $"/preactive-card/{data.config.msisdn}/activation/initiate?channel={OteloBaseRequest.Channel}";
            }
            else if (data.activationType == Easy.Domain.Common.Enums.EActivationType.portDefault)
            {
                this.authRequired = false;

                this.url = $"/product-order-mnp/initiate?channel={OteloBaseRequest.Channel}";
            }
            else if (data.activationType == Easy.Domain.Common.Enums.EActivationType.belatedPorting)
            {
                this.url = $"/customers/{data.config.msisdn}/belated-porting/initiate?channel={OteloBaseRequest.Channel}";
                this.authRequired = true;
            }
            else if (data.activationType == Easy.Domain.Common.Enums.EActivationType.existingCustomer)
            {
                this.url = $"/customers/{data.config.msisdn}/booked-products/tariff/initiate?channel={OteloBaseRequest.Channel}";
                this.authRequired = true;
                this.method = System.Net.Http.HttpMethod.Put;
            }
            else if (data.activationType == Easy.Domain.Common.Enums.EActivationType.bookService)
            {
                this.url = $"/customers/{data.config.msisdn}/booked-products/tariffoption/initiate?channel={OteloBaseRequest.Channel}";
                this.authRequired = true;
                this.method = System.Net.Http.HttpMethod.Put;
            }
        }
    }
}
