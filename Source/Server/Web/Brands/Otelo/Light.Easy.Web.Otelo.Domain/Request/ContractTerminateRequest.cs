using Light.Easy.Domain.Security;
using Light.Easy.Domain.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Request
{
    public class ContractTerminateRequest : OteloBaseRequest
    {
        public ContractTerminateRequest(OperationContext operation) : base(operation)
        {
            this.model = operation.model;
            this.url = $"/customers/{operation.clientContext.clientId}/contract-termination/?channel={OteloBaseRequest.Channel}";// &retailerId={operation.principal.VoId}";
            this.method = System.Net.Http.HttpMethod.Put;
            this.authRequired = true;
        }
    }

    public class ContractDismissalRequest : OteloBaseRequest
    {
        public ContractDismissalRequest(OperationContext operation) : base(operation)
        {
            this.model = operation.model;
            this.url = $"/customers/{operation.clientContext.clientId}/contract-dismissal/?channel={OteloBaseRequest.Channel}";// &retailerId={operation.principal.VoId}";
            this.method = System.Net.Http.HttpMethod.Put;
            this.authRequired = true;
        }
    }
}
