namespace Light.Easy.Osf.BusinessLogic.Soap
{
    using Microsoft.Extensions.Logging;
    using System;
    using System.ServiceModel.Description;
    using System.ServiceModel.Dispatcher;

    // Endpoint behavior
    public class LightEndpointBehavior : IEndpointBehavior
    {
        private readonly IServiceProvider serviceProvider;

        public LightEndpointBehavior(IServiceProvider serviceProvider)
        {
            this.serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        }

        public void AddBindingParameters(ServiceEndpoint endpoint, System.ServiceModel.Channels.BindingParameterCollection bindingParameters)
        {
            // No implementation necessary
        }

        public void ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)
        {
            var logger = this.serviceProvider.GetService(typeof(ILogger<LightMessageInspector>)) as ILogger<LightMessageInspector>;
            clientRuntime.ClientMessageInspectors.Add(new LightMessageInspector(logger));
        }

        public void ApplyDispatchBehavior(ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher)
        {
            // No implementation necessary
        }

        public void Validate(ServiceEndpoint endpoint)
        {
            // No implementation necessary
        }
    }
}
