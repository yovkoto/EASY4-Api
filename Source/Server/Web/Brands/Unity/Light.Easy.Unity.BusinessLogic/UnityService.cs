namespace Light.Easy.Unity.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Unity.BusinessLogic.Abstractions;
    using Light.Easy.Unity.Domain;
    using Microsoft.Extensions.Options;
    using System;
    using System.ServiceModel;
    using System.ServiceModel.Channels;
    using System.Threading.Tasks;

    internal class UnityService : IUnityService, IAvailabilityService
    {
        const string Transation_Reference_Name = "UNITY_LIGHTDS_EASY4";

        private readonly UnitySettings settings;
        private readonly IMapper mapper;

        public UnityService(IOptionsMonitor<UnitySettings> settings, IMapper mapper)
        {
            this.settings = settings.CurrentValue;
            this.mapper = mapper;
        }

        public async Task<AvailabilityBrand> GetAvailabilityAsync(string city, string zip, string street)
        {
            var client = await this.CreateClient();
            OperationContextScope scope = null;

            try
            {
                var req = new SelfCareWebServiceReference.pscGetBuildingsRequest()
                {
                    city = city,
                    zip = zip,
                    street = street
                };

                scope = SetAuthenticationForRequest(client, req);

                var res = await client.pscGetBuildingsAsync(req);

                string tran = res.@out.transactionReference;

                scope.Dispose(); // TODO dispose is correct here ?

                return this.mapper.Map<AvailabilityBrand>(res.@out); // TODO mapper profile
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                // scope.Dispose();
            }
        }

        private async Task<SelfCareWebServiceReference.SelfCareWebServiceClient> CreateClient()
        {

            var httpBinding = new BasicHttpBinding(BasicHttpSecurityMode.Transport)
            {
                MaxReceivedMessageSize = Int32.MaxValue,
                MaxBufferSize = Int32.MaxValue
            };

            SelfCareWebServiceReference.SelfCareWebServiceClient client = new SelfCareWebServiceReference.SelfCareWebServiceClient(httpBinding, new EndpointAddress(this.settings.UnityProxyUrl));

            client.ChannelFactory.Credentials.ServiceCertificate.SslCertificateAuthentication = new System.ServiceModel.Security.X509ServiceCertificateAuthentication();
            client.ChannelFactory.Credentials.ServiceCertificate.SslCertificateAuthentication.CertificateValidationMode = System.ServiceModel.Security.X509CertificateValidationMode.None;

            await client.OpenAsync();

            return client;
        }

        private OperationContextScope SetAuthenticationForRequest(SelfCareWebServiceReference.SelfCareWebServiceClient client, SelfCareWebServiceReference.webServiceRequest request)
        {
            var scope = new OperationContextScope(client.InnerChannel); // use to add headers
            OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = new HttpRequestMessageProperty()
            {
                Headers =
                        {
                            { "customerIP", this.settings.CustomerIp },
                            { "client_id", this.settings.ClientId},
                            { "client_secret", this.settings.ClientSecret}
                        }
            };
            request.transactionReference = $"{Transation_Reference_Name}_{Guid.NewGuid()}";

            request.authToken = this.settings.AuthToken;
            request.pscAuthentication = new SelfCareWebServiceReference.pscAuthentication()
            {
                clientType = this.settings.ClientType,
                clientApplication = this.settings.ClientApplication,
                salesId = this.settings.SalesId
            };

            return scope;
        }
    }
}
