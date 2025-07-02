namespace Light.Easy.Web.IO.BusinessLogic
{
    using System;
    using System.Threading.Tasks;
    using Amazon.Runtime;
    using Amazon.SimpleNotificationService;
    using Amazon.SimpleNotificationService.Model;
    using Light.Easy.Web.IO.Domain.Config;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;

    internal class SmsServiceAwsSns : Abstractions.Services.ISmsService, IDisposable
    {
        private readonly IOptionsMonitor<SmppSettings> options;
        private readonly ILogger logger;

        private readonly AmazonSimpleNotificationServiceClient snsClient;

        public SmsServiceAwsSns(SmppSettings options, ILogger<SmsServiceAwsSns> logger)
        {
            this.snsClient = new AmazonSimpleNotificationServiceClient(new BasicAWSCredentials(this.options.CurrentValue.SystemId, this.options.CurrentValue.Password));
            this.logger = logger;
        }

        public async Task Send(string reciever, string text)
        {
            if (string.IsNullOrEmpty(reciever) || string.IsNullOrEmpty(text))
            {
                return;
            }

            var msgAttrs = new System.Collections.Generic.Dictionary<string, MessageAttributeValue>
            {
                { "AWS.SNS.SMS.SMSType", new MessageAttributeValue() { StringValue = "Transactional", DataType = "String" } },
                { "AWS.SNS.SMS.SenderID", new MessageAttributeValue() { StringValue = "VfEasy", DataType = "String" } }
            };

            // Now actually send the message.
            var request = new PublishRequest
            {
                Message = text,
                PhoneNumber = reciever,
                MessageAttributes = msgAttrs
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

        public void Dispose()
        {
            if (this.snsClient != null)
            {
                this.snsClient.Dispose();
            }
        }
    }
}
