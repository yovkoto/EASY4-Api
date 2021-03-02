namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Brand.Domain;
    using Light.Easy.Domain.Security;

    public class OteloBaseRequest : ApiRequest
    {
        public static string Channel => "POS";

        public OteloBaseRequest() { }

        public OteloBaseRequest(OperationContext context) : base(context) { }
    }
}
