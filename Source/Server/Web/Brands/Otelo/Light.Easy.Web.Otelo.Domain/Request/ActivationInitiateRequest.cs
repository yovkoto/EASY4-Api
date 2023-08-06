namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using System.Linq;

    public class ActivationInitiateRequest : OrderRequest
    {
        public ActivationInitiateRequest(
            OperationContext context,
            BrandDTO epmPortfolio,
            CustomerDTO customer)
            : base(context, epmPortfolio, customer)
        {
            var data = this.Operation.Model as OrderDTO;

            this.Method = System.Net.Http.HttpMethod.Post;

            if (data.ActivationType == Easy.Domain.Common.Enums.EActivationType.actDefault)
            {
                this.AuthRequired = false;

                ((Order)this.Model).PreactiveAuthentication = new ActivationCheckRemote()
                {
                    Code = data.Config.First().ActivationCode
                };

                this.Url = $"/preactive-card/{data.Config.First().Msisdn}/activation/initiate?channel={OteloBaseRequest.Channel}";
            }
            else if (data.ActivationType == Easy.Domain.Common.Enums.EActivationType.portDefault)
            {
                this.AuthRequired = false;

                this.Url = $"/product-order-mnp/initiate?channel={OteloBaseRequest.Channel}";
            }
            else if (data.ActivationType == Easy.Domain.Common.Enums.EActivationType.belatedPorting)
            {
                this.Url = $"/customers/{data.Config.First().Msisdn}/belated-porting/initiate?channel={OteloBaseRequest.Channel}";
                this.AuthRequired = true;
            }
            else if (data.ActivationType == Easy.Domain.Common.Enums.EActivationType.updateContract)
            {
                this.Url = $"/customers/{data.Config.First().Msisdn}/booked-products/tariff/initiate?channel={OteloBaseRequest.Channel}";
                this.AuthRequired = true;
                this.Method = System.Net.Http.HttpMethod.Put;
            }
            else if (data.ActivationType == Easy.Domain.Common.Enums.EActivationType.bookService)
            {
                this.Url = $"/customers/{data.Config.First().Msisdn}/booked-products/tariffoption/initiate?channel={OteloBaseRequest.Channel}";
                this.AuthRequired = true;
                this.Method = System.Net.Http.HttpMethod.Put;
            }
            else if (data.ActivationType == Easy.Domain.Common.Enums.EActivationType.removeService)
            {
                this.Url = $"/customers/{data.Config.First().Msisdn}/booked-products/tariffoption/cancel/initiate?channel={OteloBaseRequest.Channel}";
                this.AuthRequired = true;
                this.Method = System.Net.Http.HttpMethod.Put;
                this.Model = new RemoveOption()
                {
                    OptionId = data.Selection.Children[0].Id,
                    VoId = context.Principal.VoId
                };
            }
        }
    }
}
