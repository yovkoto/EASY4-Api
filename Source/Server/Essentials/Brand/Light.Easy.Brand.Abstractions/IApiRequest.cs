namespace Light.Easy.Brand.Abstractions
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Security;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Security.Principal;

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

        bool IsLegacy { get; set; }

        bool NoBrandRelatedRequest { get; set; }

        JsonSerializerSettings SerializerSettings { get; set; }

        object ModelReduced { get; set; }

        string GetHeaders();
    }

    /// <summary>
    /// will be used for cleaning the log request for kibana when it comes to idnow archiving.
    /// </summary>
    public interface IArchiveLog
    {
    }
}
