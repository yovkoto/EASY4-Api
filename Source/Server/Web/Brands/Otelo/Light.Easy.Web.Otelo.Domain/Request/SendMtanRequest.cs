namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Otelo.Domain.Model;
    using System.Net.Http;

    public class SendMtanRequest : OteloBaseRequest
    {
        public SendMtanRequest(OperationContext context)
            : base(context)
        {
            CustomerLogin data = this.Operation.Model as CustomerLogin;
            MtanBody mtanBody = new MtanBody()
            {
                Msisdn = data.Username,
                Agent = context.Principal.VoId,
            };
            this.Url = $"/authorization/send-mtan?channel={Channel}";
            this.AuthRequired = true;
            this.Method = HttpMethod.Post;
            this.Model = mtanBody;
        }
    }
}
