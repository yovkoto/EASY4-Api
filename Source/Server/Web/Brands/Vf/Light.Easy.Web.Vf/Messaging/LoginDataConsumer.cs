namespace Light.Easy.Web.Vf.Messaging
{
    using System;
    using System.IO;
    using System.Threading.Tasks;
    using System.Xml;
    using GreenPipes;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using Newtonsoft.Json;

    public class GetLoginDataConsumerDefinition : MassTransit.Definition.ConsumerDefinition<LoginDataConsumer>
    {
        private const int RetryCount = 3;
        private const int RetryInterval = 3_000;

        public GetLoginDataConsumerDefinition()
        {
            EndpointName = "get-login-data-vf";
        }

        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<LoginDataConsumer> consumerConfigurator)
        {
            endpointConfigurator.UseMessageRetry(r => r.Interval(RetryCount, RetryInterval));

            base.ConfigureConsumer(endpointConfigurator, consumerConfigurator);
        }
    }

    public class LoginDataConsumer : IConsumer<LoginData>
    {
        public async Task Consume(ConsumeContext<LoginData> context)
        {
            if (context.Message.Brand != "VF")
                return;

            string jsonMessage = JsonConvert.SerializeObject(context.Message);
            context.Message.ReactionStack.Push(new Reaction() { Type = "Bus", Target = "VF" });
            XmlDocument xmlDocument = JsonConvert.DeserializeXmlNode(jsonMessage, "Root");
            string formattedXml = FormatXml(xmlDocument);
            var xmlMessage = new XmlMessage
            {
                XmlContent = formattedXml
            };

            await context.Publish<XmlMessage>(xmlMessage);
        }

        private static string FormatXml(XmlDocument xmlDocument)
        {
            var stringWriter = new StringWriter();
            using (var xmlTextWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings
            {
                Indent = true,
                IndentChars = "    ", // 4 spaces for indentation, adjust as needed
                NewLineChars = Environment.NewLine,
                NewLineHandling = NewLineHandling.Replace,
            }))
            {
                xmlDocument.Save(xmlTextWriter);
            }

            return stringWriter.ToString();
        }
    }
    public class XmlMessage
    {
        public string XmlContent { get; set; }
    }
}
