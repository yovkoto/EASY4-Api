namespace Light.Easy.Web.Cable.Domain.Request
{
    using Light.Easy.Brand.Domain;
    using Light.Easy.Domain.Web.Context;

    public class CableBaseRequest : ApiRequest
    {
        public static string Channel => "POS";

        public CableBaseRequest() { }

        public CableBaseRequest(OperationContext context) : base(context) { }
    }
}
