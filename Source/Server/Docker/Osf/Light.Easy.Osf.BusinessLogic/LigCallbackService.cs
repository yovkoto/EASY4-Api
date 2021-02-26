namespace Light.Easy.Osf.BusinessLogic
{
    using LigCallbackReference;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.Extensions.Options;
    using System;
    using System.Security.Cryptography.X509Certificates;
    using System.ServiceModel;
    using System.ServiceModel.Channels;
    using System.Threading.Tasks;

    internal class LigCallbackService : ILigCallbackService
    {
        private readonly OsfSettings settings;
        private readonly IServiceProvider serviceProvider;

        public LigCallbackService(IOptionsMonitor<OsfSettings> settings, IServiceProvider serviceProvider)
        {
            this.settings = settings.CurrentValue ?? throw new ArgumentNullException(nameof(settings));

            this.serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        }

        public async Task<bool> GetDocumentCallback(string auftragId)
        {
            OperationContextScope scope = null;
            try
            {
                var client = await this.InitClientAsync();

                scope = new OperationContextScope(client.InnerChannel); // use to add headers

                OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = new HttpRequestMessageProperty()
                {
                    Headers =
                         {
                             { "quellenId", "EASYPORTAL" },
                             { "Auftraggeber", "99999999" },
                         },
                };
                var sh = new SecurityHeaderType()
                {
                };

                var item = new BestaetigeVersandEvent()
                {
                    bestaetigeVersandOutput = new BestaetigeVersandOutput() { auftragId = auftragId, result = true, auftragStatus = "initial", externeId = "ae9ecf43-5aaf-4b3c-925c-1e26a5785803" },
                };

                var custReaction = new customerReactionStatusResponse()
                {
                    requestId = auftragId,
                    changed = DateTime.Now.AddMinutes(-5),
                    reactionStatus = ReactionStatusType.initiated,
                };
                var outEv = new BestaetigeVersandOutput() { };
                var request = new sendDocumentOmCallbackRequest()
                {
                    Item = custReaction,
                };

                await client.SendDocumentCallbackAsync(sh, request);

                return true;
            }
            catch
            {
                throw;
            }
            finally
            {
                scope.Dispose();
            }
        }

        private async Task<OMCallbackTypeClient> InitClientAsync()
        {
            string ligUrl = this.settings.Lig.LigUrl;

            bool passCert = this.settings.Lig.Certificate.UseCert;

            BasicHttpsBinding l_Binding = new BasicHttpsBinding(BasicHttpsSecurityMode.Transport);

            if (passCert)
            {
                l_Binding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Certificate; // not needed proxy will do it for us
            }

            CustomBinding binding = new CustomBinding(l_Binding);
            MessageEncodingBindingElement l_EncodingElement = binding.Elements.Find<MessageEncodingBindingElement>();
            l_EncodingElement.MessageVersion = MessageVersion.CreateVersion(EnvelopeVersion.Soap12, AddressingVersion.None);

            var endpoint = new EndpointAddress(this.settings.Lig.CallbackUrl); // https://vfdelig.mvtc.vodafone.com:6082/vf/de/lig3/eecc/om

            OMCallbackTypeClient client = new OMCallbackTypeClient(binding, endpoint);

            if (passCert)
            {
                // security => // not needed proxy will do it for us
                X509Certificate2 certificate = new X509Certificate2(this.settings.Lig.Certificate.CertName, this.settings.Lig.Certificate.CertPass);
                client.ClientCredentials.ClientCertificate.Certificate = certificate;
                client.ClientCredentials.ServiceCertificate.DefaultCertificate = certificate;
            }

            client.ChannelFactory.Endpoint.EndpointBehaviors.Add(new Soap.LightEndpointBehavior(this.serviceProvider));

            await client.OpenAsync();

            return client;
        }
    }
}
