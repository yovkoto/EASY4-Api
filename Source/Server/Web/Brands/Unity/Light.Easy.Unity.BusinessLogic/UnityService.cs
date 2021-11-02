namespace Light.Easy.Unity.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Unity.BusinessLogic.Abstractions;
    using Light.Easy.Unity.Domain;
    using Microsoft.Extensions.Options;
    using System;
    using System.ServiceModel;
    using System.Threading.Tasks;

    internal class UnityService : IUnityService, IAvailabilityService
    {
        const string Transation_Reference_Name = "UNITY_LIGHTDS_EASY4";

        private readonly IOptionsMonitor<UnitySettings> settings;
        private readonly IMapper mapper;

        public UnityService(IOptionsMonitor<UnitySettings> settings, IMapper mapper)
        {
            this.settings = settings;
            this.mapper = mapper;
        }

        public async Task<AvailabilityBrand> GetAvailabilityAsync(string city, string zip, string street)
        {
            var client = await this.CreateClient();
            var req = new SelfCareWebServiceReference.pscGetBuildingsRequest()
            {
                city = city,
                zip = zip,
                street = street
            };

            SetAuthenticationForRequest(req);

            var res = await client.pscGetBuildingsAsync(req);

            return this.mapper.Map<AvailabilityBrand>(res.@out);
        }

        private async Task<SelfCareWebServiceReference.SelfCareWebServiceClient> CreateClient()
        {

            var httpBinding = new BasicHttpBinding(BasicHttpSecurityMode.Transport)
            {
                MaxReceivedMessageSize = Int32.MaxValue,
                MaxBufferSize = Int32.MaxValue
            };

            SelfCareWebServiceReference.SelfCareWebServiceClient client = new SelfCareWebServiceReference.SelfCareWebServiceClient(httpBinding, new EndpointAddress(this.settings.CurrentValue.UnityProxyUrl));

            // Auth
            client.Endpoint.EndpointBehaviors.Add(new AuthEndpointBehavior(this.settings));
            client.ChannelFactory.Credentials.ServiceCertificate.SslCertificateAuthentication = new System.ServiceModel.Security.X509ServiceCertificateAuthentication();
            client.ChannelFactory.Credentials.ServiceCertificate.SslCertificateAuthentication.CertificateValidationMode = System.ServiceModel.Security.X509CertificateValidationMode.None;

            await client.OpenAsync();

            return client;
        }

        private void SetAuthenticationForRequest(SelfCareWebServiceReference.webServiceRequest request)
        {
            request.transactionReference = $"{Transation_Reference_Name}_{Guid.NewGuid()}";

            request.authToken = this.settings.CurrentValue.AuthToken;
            request.pscAuthentication = new SelfCareWebServiceReference.pscAuthentication()
            {
                clientType = this.settings.CurrentValue.ClientType,
                clientApplication = this.settings.CurrentValue.ClientApplication,
                salesId = this.settings.CurrentValue.SalesId
            };
        }
    }
}
