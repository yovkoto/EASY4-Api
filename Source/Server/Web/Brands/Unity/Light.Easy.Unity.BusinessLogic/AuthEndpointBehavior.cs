namespace Light.Easy.Unity.BusinessLogic
{
    using Light.Easy.Unity.Domain;
    using System;
    using System.ServiceModel.Channels;
    using System.ServiceModel.Description;
    using System.ServiceModel.Dispatcher;

    public class AuthEndpointBehavior : IEndpointBehavior
    {
        private readonly UnitySettings settings;

        public AuthEndpointBehavior(UnitySettings settings)
        {
            this.settings = settings;
        }

        public void AddBindingParameters(ServiceEndpoint endpoint, BindingParameterCollection bindingParameters) { }

        public void ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)
        {
            clientRuntime.ClientMessageInspectors.Add(new AddAuthMessageInspector(this.settings));
        }

        public void ApplyDispatchBehavior(ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher) { }

        public void Validate(ServiceEndpoint endpoint) { }
    }
}
