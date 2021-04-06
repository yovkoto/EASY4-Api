namespace Light.Easy.Unity.BusinessLogic
{
    using Light.Easy.Unity.BusinessLogic.Abstractions;
    using Light.Easy.Unity.Domain;
    using Microsoft.Extensions.Options;
    using System;
    using System.ServiceModel;
    using System.Threading.Tasks;

    internal class UnityService : IUnityService
    {
        private readonly UnitySettings settings;
        OperationContextScope scope;
        WebSelfCareServiceReference.SelfCareWebServiceClient client;

        public UnityService(IOptionsMonitor<UnitySettings> settings)
        {
            this.settings = settings.CurrentValue;
        }

        public Task GetAvailabilityAsync() => throw new NotImplementedException();

        private void Init(string apiUrl, string customerIp, string clientId, string clientSecret, string authToken, string clientApplication, string clientType, string salesId)
        {
            var httpBinding = new BasicHttpBinding(BasicHttpSecurityMode.Transport);
            httpBinding.MaxReceivedMessageSize = Int32.MaxValue;
            httpBinding.MaxBufferSize = Int32.MaxValue;
            client = new WebSelfCareServiceReference.SelfCareWebServiceClient(httpBinding, new EndpointAddress(apiUrl));
            //client.Open(); // TODO
            //// add custom auth headers

            //this.authToken = authToken;

            //this.clientApplication = clientApplication;
            //this.clientType = clientType;
            //this.salesId = salesId;

            //this.clientId = clientId;
            //this.customerIp = customerIp;
            //this.clientSecret = clientSecret;
        }
    }
}
