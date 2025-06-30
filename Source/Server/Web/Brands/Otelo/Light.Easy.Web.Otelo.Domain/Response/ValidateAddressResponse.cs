namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Api;
    using Light.Easy.Web.Otelo.Domain.Model.Validation;
    using Light.Easy.Web.Otelo.Domain.Response;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Net;

    public class ValidateAddressResponse : OteloBaseResponse, IApiResponse<Address>,
        IHasCustomResponseProcessing
    {
        public new Address Data { get; set; }

        [JsonIgnore]
        public Dictionary<HttpStatusCode, ProcessCustomResponseDelegate> CustomProcessors { get; }

        public ValidateAddressResponse()
        {
            this.CustomProcessors = new Dictionary<HttpStatusCode, ProcessCustomResponseDelegate>()
            {
                { HttpStatusCode.UnprocessableEntity,  this.DeserializeAddressCorrection }
            };
        }

        private void DeserializeAddressCorrection(IApiRequest request)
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
