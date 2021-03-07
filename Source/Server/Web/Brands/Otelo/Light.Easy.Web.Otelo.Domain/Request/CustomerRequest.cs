namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Brand.Domain;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model.Document;

    public class CustomerRequest : OteloBaseRequest
    {
        public CustomerRequest(OperationContext context) : base(context)
        {
            CustomerLogin login = this.operation.model as CustomerLogin;
            this.url = $"/customers/{login.username}";
            this.method = System.Net.Http.HttpMethod.Get;
            this.authRequired = true;
        }
    }

    public class CustomerConsumptionRequest : CustomerRequest
    {
        public CustomerConsumptionRequest(OperationContext context) : base(context)
        {
            CustomerLogin login = this.operation.model as CustomerLogin;
            this.url = $"/customers/{login.username}/consumption/summary";
            this.method = System.Net.Http.HttpMethod.Get;
            this.authRequired = true;
        }
    }

    public class CustomerDocuments : CustomerRequest
    {
        public CustomerDocuments(OperationContext context) : base(context)
        {
            Document doc = this.operation.model as Document;

            if(context.type == Easy.Domain.Common.Enums.ERequestType.loadCustomerDocuments)
                this.url = $"/customers/{doc.login.username}/documents";
            else
                this.url = $"/customers/{doc.login.username}/documents/{doc.type.ToString()}/{doc.id}";

            this.method = System.Net.Http.HttpMethod.Get;
            this.authRequired = true;
        }
    }
}
