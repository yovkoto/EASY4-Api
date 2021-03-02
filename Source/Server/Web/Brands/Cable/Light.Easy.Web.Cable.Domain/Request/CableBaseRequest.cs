namespace Light.Easy.Web.Cable.Domain.Request
{
    using Light.Easy.Brand.Domain;
    using Light.Easy.Domain.Security;

    public class CableBaseRequest : ApiRequest
    {
        public static string Channel => "POS";

        public CableBaseRequest() { }

        public CableBaseRequest(OperationContext context) : base(context) { }
    }
}
