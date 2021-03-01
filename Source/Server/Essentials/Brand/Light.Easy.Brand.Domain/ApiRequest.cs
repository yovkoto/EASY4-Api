using Light.Easy.Brand.Abstractions;
using Light.Easy.Domain.Common.Enums;
using Light.Easy.Domain.Shared.Utils;
using Light.Easy.Domain.Web.Context;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Security.Principal;

namespace Light.Easy.Brand.Domain
{
    public class ApiRequest : IApiRequest
    {
        public ApiRequest() { }

        public ApiRequest(OperationContext context) {
            this.operation = context;
        }

        public string url { get; set; }

        public HttpMethod method { get; set; } = HttpMethod.Get;

        public Dictionary<string, string> headers { get; set; }

        public object model { get; set; }

        public bool authRequired { get; set; } = false;

        public IPrincipal principal { get; set; }

        public EApiRequestBatchType batchType { get; set; } = EApiRequestBatchType.breakOnError;

        public IEnumerable<int> successCodes { get; set; } = new List<int>() { (int)HttpStatusCode.OK };

        public OperationContext operation { get; set; }
    }
}
