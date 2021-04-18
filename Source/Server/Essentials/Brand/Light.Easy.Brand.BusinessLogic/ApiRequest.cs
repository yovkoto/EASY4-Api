namespace Light.Easy.Brand.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Security;
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Linq;
    using System.Net.Http;
    using System.Security.Principal;

    public class ApiRequest : IApiRequest
    {
        public ApiRequest()
        {
            this.headers = new Dictionary<string, string>()
            {
                { Constants.HttpHeaders.XTransaction, this.requestId.ToString() }
            };
        }

        public ApiRequest(OperationContext context) : this()
        {
            this.operation = context;

            this.compatibility = context.compatibility;
        }

        public string GetHeaders()
        {
            if (this.headers == null)
                return null;

            return string.Join(Defaults.DefaultListSeparator, this.headers.Select(x => $"{x.Key}={x.Value}").ToList());
        }

        public string url { get; set; }

        public HttpMethod method { get; set; } = HttpMethod.Get;

        public Dictionary<string, string> headers { get; set; }

        public object model { get; set; }

        public string compatibility { get; set; }

        // default value should be false 
        public bool authRequired { get; set; } = false;

        public Guid requestId { get; set; } = Guid.NewGuid();

        public IPrincipal principal { get; set; }

        public EApiRequestBatchType batchType { get; set; } = EApiRequestBatchType.breakOnError;

        public IEnumerable<int> successCodes { get; set; } = new List<int>() { (int)HttpStatusCode.OK };

        public OperationContext operation { get; set; }
    }
}
