using Light.Easy.Domain.Common.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Api
{
    public class ApiErrorOtelo : ApiError, IApiError
    {
        public new ApiErrorDetailOtelo Detail { get; set; }
    }

    public class ApiErrorDetailOtelo : ApiErrorDetail
    { 
        [JsonProperty("corrected_address")]
        public Model.Base.Address Address { get; set; }
    }
}
