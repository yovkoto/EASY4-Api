using Light.Easy.Brand.Abstractions;
using Light.Easy.Domain.Common.Enums;
using Light.Easy.Domain.Shared.Utils;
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
        public string url { get; set; }

        public virtual HttpMethod method { get; set; }

        public Dictionary<string, string> values { get; set; }

        public object model { get; set; }

        public IPrincipal principal { get; set; }

        public EApiRequestBatchType batchType { get; set; } = EApiRequestBatchType.breakOnError;

        public IEnumerable<int> successCodes { get; set; } = new List<int>() { (int)HttpStatusCode.OK };
    }
}
