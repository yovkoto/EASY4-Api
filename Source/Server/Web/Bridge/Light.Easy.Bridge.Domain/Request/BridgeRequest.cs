namespace Light.Easy.Bridge.Domain.Request
{
    using System.Linq;
    using System.Net.Http;
    using Light.Easy.Bridge.Domain.Model;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using static Light.Easy.Bridge.Domain.Request.BridgeBaseRequst;
    using static Light.Easy.Domain.Common.Constants;

    public class BridgeRequest : BridgeBaseRequest
    {
        public BridgeRequest(OperationContext context)
        {
            var m = context.Model as BridgeBase;

            EasyConnection brandApi = null;

            if (m.Type == (int)Light.Easy.Domain.Common.Enums.EComType.SMSDirtect)
            {
                brandApi = ContainerContext.Current.Configuration
                    .Local.Interfaces.Where(x => x.Id == InterfaceKeys.ApiBridgeSms).First();
            }
            else if (m.Type == (int)Light.Easy.Domain.Common.Enums.EComType.EMail)
            {
                brandApi = ContainerContext.Current.Configuration
                    .Local.Interfaces.Where(x => x.Id == InterfaceKeys.ApiBridgeMail).First();

                context.Model = EmailBridge.CreateInstance((Email)context.Model);
            }
            else
            {
                throw new EasyException(ErrorCodes.Container.Gateway.InvalidBridgeType);
            }

            this.Model = context.Model;
            this.Operation = context;
            this.Method = HttpMethod.Post;
            this.Url = brandApi.Url;
            this.Credentials = string.IsNullOrEmpty(brandApi.Username) ? null : new NetCredentials()
            {
                Username = brandApi.Username,
                Password = brandApi.Password
            };
        }
    }
}
