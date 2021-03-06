namespace Light.Easy.Brand.Abstractions
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Security;
    using System;
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Security.Principal;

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

        Guid requestId { get; set; }

        string GetHeaders();
    }
}
