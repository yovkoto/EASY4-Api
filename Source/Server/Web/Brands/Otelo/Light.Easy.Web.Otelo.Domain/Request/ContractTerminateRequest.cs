namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;

    public class ContractTerminateRequest : OteloBaseRequest
    {
        public ContractTerminateRequest(OperationContext operation)
            : base(operation)
        {
            this.Model = operation.Model;
            this.Url = $"/customers/{operation.ClientContext.ClientId}/contract-termination/?channel={OteloBaseRequest.Channel}"; // &retailerId={operation.principal.VoId}";
            this.Method = System.Net.Http.HttpMethod.Put;
            this.AuthRequired = true;
        }
    }

    public class ContractDismissalRequest : OteloBaseRequest
    {
        public ContractDismissalRequest(OperationContext operation)
            : base(operation)
        {
            this.Model = operation.Model;
            this.Url = $"/customers/{operation.ClientContext.ClientId}/contract-dismissal/?channel={OteloBaseRequest.Channel}"; // &retailerId={operation.principal.VoId}";
            this.Method = System.Net.Http.HttpMethod.Put;
            this.AuthRequired = true;
        }
    }
}
