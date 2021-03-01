using Light.Easy.Domain.Common.Enums;
using Light.Easy.Domain.Web.Context;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Security.Principal;
using System.Text;

namespace Light.Easy.Brand.Abstractions
{
    public interface IApiRequest
    {
        string url { get; set; }

        HttpMethod method { get; set; }

        Dictionary<string, string> headers { get; set; }

        object model { get; set; }

        bool authRequired { get; set; }

        IPrincipal principal { get; set; }

        IEnumerable<int> successCodes { get; }

        EApiRequestBatchType batchType { get; set; }

        OperationContext operation { get; set; }
    }
}
