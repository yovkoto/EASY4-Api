namespace Light.Easy.Cable.Domain.Request
{
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Security;

    public class CableBaseRequest : ApiRequest
    {
        public static string Channel => "POS";

        public CableBaseRequest()
        {
        }

        public CableBaseRequest(OperationContext context)
            : base(context)
        {
        }
    }
}
