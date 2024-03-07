namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Web.Otelo.Domain.Model.Legacy;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class ImeiRegisterResponse : OteloBaseResponse, IApiResponse<ImeiRegister>, IApiAfterApply, IDynamicFieldResponse, IApiSkipDirectTypeSer
    {
        public new ImeiRegister Data { get; set; }

        public void ApplyAfter(IApiRequest request)
        {
            var response = JsonConvert.DeserializeObject<List<ImeiRegister>>(this.Result.Raw);
            this.Data = response[0];
        }
    }
}
