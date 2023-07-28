namespace Light.Easy.Dsl.Web.Messaging
{
    using Light.Easy.Domain.Shared.Models;
    using MassTransit.ConsumeConfigurators;
    using MassTransit;
    using System.Threading.Tasks;
    using System;
    using Newtonsoft.Json;
    using GreenPipes;
    using System.IO;
    using System.Xml;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Abstractions;

    public class GetLoginDataConsumerDefinition : MassTransit.Definition.ConsumerDefinition<LoginDataConsumer>
    {
        const int RetryCount = 3;
        const int RetryInterval = 3_000;

        public GetLoginDataConsumerDefinition()
        {
            EndpointName = "get-login-data-dsl";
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
            if (context.Message.Brand != "DSL")
                return;

            string jsonMessage = JsonConvert.SerializeObject(context.Message);
            context.Message.ReactionStack.Push(new Reaction() { Type = "Bus", Target = "DSL" });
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
