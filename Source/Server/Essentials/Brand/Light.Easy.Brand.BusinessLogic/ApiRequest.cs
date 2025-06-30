namespace Light.Easy.Brand.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Security;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Security.Principal;

    public class ApiRequest : IApiRequest
    {
        // the value is no longer the fnvoid because of https://lightds.atlassian.net/browse/LDEV-1408
        public const string Void = "97564551";

        public ApiRequest()
        {
            this.Headers = new Dictionary<string, string>()
            {
                { Constants.HttpHeaders.XTransaction, this.RequestId.ToString() }
            };
        }

        public ApiRequest(OperationContext context)
            : this()
        {
            this.Operation = context;

            this.Compatibility = context.Compatibility;
        }

        public JsonSerializerSettings SerializerSettings { get; set; }

        public string Url { get; set; }

        public NetCredentials Credentials { get; set; }

        public HttpMethod Method { get; set; } = HttpMethod.Get;

        public Dictionary<string, string> Headers { get; set; }

        public object Model { get; set; }

        public string Compatibility { get; set; }

        // default value should be false
        public bool AuthRequired { get; set; } = false;

        public Guid RequestId { get; set; } = Guid.NewGuid();

        public IPrincipal Principal { get; set; }

        public EApiRequestBatchType BatchType { get; set; } = EApiRequestBatchType.breakOnError;

        public IEnumerable<int> SuccessCodes { get; set; } = new List<int>() { (int)HttpStatusCode.OK, (int)HttpStatusCode.Created };

        public OperationContext Operation { get; set; }

        public bool IsLegacy { get; set; } = false;

        public bool NoBrandRelatedRequest { get; set; } = false;

        public object ModelReduced { get; set; }

        public string GetHeaders()
        {
            if (this.Headers == null)
            {
                return null;
            }

            return string.Join(Defaults.DefaultListSeparator, this.Headers.Select(x => $"{x.Key}={x.Value}").ToList());
        }
    }
}
