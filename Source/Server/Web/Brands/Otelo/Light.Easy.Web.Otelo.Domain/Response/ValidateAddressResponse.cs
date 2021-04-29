namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Web.Otelo.Domain.Api;
    using Light.Easy.Web.Otelo.Domain.Model.Validation;
    using Light.Easy.Web.Otelo.Domain.Response;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    public class ValidateAddressResponse : OteloBaseResponse, IApiResponse<Domain.Model.Validation.Address>, IApiAfterApply
    {
        //public void SetData(IEnumerable<Promotion> data) { this.bookablePromotions = data; }
        public new Address Data { get; set; }

        public void ApplyAfter(IApiRequest request)
        {
            if (this.Result.StatusCode == System.Net.HttpStatusCode.UnprocessableEntity)
            {
                var api = JsonConvert.DeserializeObject<ApiErrorOtelo>(this.Result.Raw);

                this.Data = new Address();
                this.Data.AppendError(new Easy.Domain.Shared.Error.EasyException(api.Status.ToString())
                {
                    ApiError = api
                });
            }
        }
    }
}
