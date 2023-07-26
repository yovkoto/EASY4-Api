namespace Light.Easy.Bridge.Domain.Request
{
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Security;

    public class BridgeBaseRequst
    {
        public class BridgeBaseRequest : ApiRequest
        {
            public static string Channel => "Gw";

            public BridgeBaseRequest()
            {
            }

            public BridgeBaseRequest(OperationContext context)
                : base(context)
            {
            }
        }
    }
}
