namespace Light.Easy.Web.Vf.Domain
{
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Security;

    public class VfBaseRequest : ApiRequest
    {
        public static string Channel => "POS";

        public VfBaseRequest()
        {
        }

        public VfBaseRequest(OperationContext context)
            : base(context)
        {
        }
    }
}
