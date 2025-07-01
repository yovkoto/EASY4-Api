namespace Light.Easy.Web.IO.BusinessLogic
{
    using System;
    using System.Threading.Tasks;
    using Amazon;
    using Amazon.Runtime;
    using Amazon.SimpleNotificationService;
    using Amazon.SimpleNotificationService.Model;
    using Light.Easy.Web.IO.Domain.Config;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;

    internal class SmsServiceAwsSns : Abstractions.Services.ISmsService
    {
        private readonly AmazonSimpleNotificationServiceClient snsClient;
        private readonly ILogger logger;
        private readonly SmppSettings options;

        public SmsServiceAwsSns(IOptionsMonitor<SmppSettings> options, ILogger<SmsService> logger)
        {
            this.options = options.CurrentValue;
            this.snsClient = new AmazonSimpleNotificationServiceClient(new BasicAWSCredentials(this.options.SystemId, this.options.Password));            
            this.logger = logger;
        }

        public async Task Send(string reciever, string text)
        {
            if (string.IsNullOrEmpty(reciever) || string.IsNullOrEmpty(text))
            {
                return;
            }

            var msgAttrs = new System.Collections.Generic.Dictionary<string, MessageAttributeValue>();
            msgAttrs.Add("AWS.SNS.SMS.SMSType", new MessageAttributeValue() { StringValue = "Transactional", DataType = "String" });
            msgAttrs.Add("AWS.SNS.SMS.SenderID", new MessageAttributeValue() { StringValue = "VfEasy", DataType = "String" });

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
    }
}
