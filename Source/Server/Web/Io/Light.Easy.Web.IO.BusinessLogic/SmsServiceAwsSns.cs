namespace Light.Easy.Web.IO.BusinessLogic
{
    using System;
    using System.Threading.Tasks;
    using Amazon;
    using Amazon.SimpleNotificationService;
    using Amazon.SimpleNotificationService.Model;
    using Light.Easy.Web.IO.Domain.Config;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;

    internal class SmsServiceAwsSns : Abstractions.Services.ISmsService
    {
        private readonly AmazonSimpleNotificationServiceClient snsClient;
        private readonly ILogger logger;

        public SmsServiceAwsSns(IOptionsMonitor<SmppSettings> options, RegionEndpoint regionEndpoint, ILogger<SmsService> logger)
        {
            this.snsClient = new AmazonSimpleNotificationServiceClient(regionEndpoint);
            this.logger = logger;
        }

        public async Task Send(string reciever, string text)
        {
            if (string.IsNullOrEmpty(reciever) || string.IsNullOrEmpty(text))
            {
                return;
            }

            // Now actually send the message.
            var request = new PublishRequest
            {
                Message = text,
                PhoneNumber = reciever,
            };

            try
            {
                var response = await this.snsClient.PublishAsync(request);
            }
            catch (Exception ex)
            {
                this.logger.LogError("Error sending message: {Exception}", ex.ToString());
            }
        }
    }
}
