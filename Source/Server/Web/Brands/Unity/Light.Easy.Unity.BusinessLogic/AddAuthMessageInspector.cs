namespace Light.Easy.Unity.BusinessLogic
{
    using Light.Easy.Unity.Domain;
    using Microsoft.Extensions.Options;
    using System.ServiceModel;
    using System.ServiceModel.Channels;
    using System.ServiceModel.Dispatcher;

    public class AddAuthMessageInspector : IClientMessageInspector
    {
        private readonly UnitySettings settings;

        public AddAuthMessageInspector(IOptionsMonitor<UnitySettings> settings)
        {
            this.settings = settings.CurrentValue;
        }

        public void AfterReceiveReply(ref Message reply, object correlationState) { }

        public object BeforeSendRequest(ref Message request, IClientChannel channel)
        {
            HttpRequestMessageProperty property = new HttpRequestMessageProperty();
            property.Headers["customerIP"] = this.settings.CustomerIp;
            property.Headers["client_id"] = this.settings.ClientId;
            property.Headers["client_secret"] = this.settings.ClientSecret;

            request.Properties.Add(HttpRequestMessageProperty.Name, property);

            return null;
        }
    }
}
