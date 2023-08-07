namespace Light.Easy.Brand.Abstractions
{
    using System;
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Security.Principal;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;

    public interface IApiRequest
    {
        string Url { get; set; }

        HttpMethod Method { get; set; }

        Dictionary<string, string> Headers { get; set; }

        object Model { get; set; }

        bool AuthRequired { get; set; }

        IPrincipal Principal { get; set; }

        IEnumerable<int> SuccessCodes { get; }

        EApiRequestBatchType BatchType { get; set; }

        OperationContext Operation { get; set; }

        NetCredentials Credentials { get; set; }

        Guid RequestId { get; set; }

        string GetHeaders();

        bool IsLegacy { get; set; }

        bool noBrandRelatedRequest { get; set; }
    }
}
