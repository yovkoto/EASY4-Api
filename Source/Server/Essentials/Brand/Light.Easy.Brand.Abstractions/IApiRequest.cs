using Light.Easy.Domain.Common.Enums;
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

        Dictionary<string, string> values { get; set; }

        object model { get; set; }

        IPrincipal principal { get; set; }

        IEnumerable<int> successCodes { get; }

        EApiRequestBatchType batchType { get; set; }
    }
}
