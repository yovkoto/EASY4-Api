namespace Light.Easy.Osf.BusinessLogic.Soap
{
    using Microsoft.Extensions.Logging;
    using System;
    using System.ServiceModel;
    using System.ServiceModel.Channels;
    using System.ServiceModel.Dispatcher;

    public class LightMessageInspector : IClientMessageInspector
    {
        private readonly ILogger logger;

        public LightMessageInspector(ILogger<LightMessageInspector> logger)
        {
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void AfterReceiveReply(ref Message reply, object correlationState)
        {
        }

        public object BeforeSendRequest(ref Message message, IClientChannel channel)
        {
            for (int i = 0; i < message.Headers.Count; i++)
            {
                var header = message.Headers[i];
                if (header.Name == "VsDebuggerCausalityData")
                {
                    // remove header it will generate invalid header name service response
                    message.Headers.RemoveAll(header.Name, header.Namespace);
                }
            }

            var newMessage = new LightCustomMessage(message);
            message = newMessage;

            this.logger.LogInformation(message.ToString());

            return null;
        }
    }
}
