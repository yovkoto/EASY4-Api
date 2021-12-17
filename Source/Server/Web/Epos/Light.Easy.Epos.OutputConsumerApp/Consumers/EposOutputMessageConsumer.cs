namespace Light.Easy.Epos.OutputConsumerApp.Consumers
{
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using System;
    using System.IO;
    using System.Threading.Tasks;

    public class EposOutputMessageConsumer : IConsumer<IEposOutputMessage>
    {
        private readonly ILogger logger;
        private readonly AppSettings options;

        public EposOutputMessageConsumer(ILogger<EposOutputMessageConsumer> logger, IOptionsMonitor<AppSettings> options)
        {
            this.logger = logger;
            this.options = options.CurrentValue;
        }

        public async Task Consume(ConsumeContext<IEposOutputMessage> context)
        {
            string fileName = context.Message.FileName;

            if (string.IsNullOrEmpty(fileName))
            {
                this.logger.LogWarning("Filеname is empty we set new name.");
                fileName = $"{DateTime.Now:yyyy-MM-dd-hh-mm-ss}-ResponseRequest.xml";
            }

            this.logger.LogTrace($"Recieved EposOutputMessage ({context.Message.CorrelationId}) writting file: {fileName}, Error: {context.Message.HasError}, IsPdf: {context.Message.IsPdf}, OrderId: {context.Message.OrderId}");

            string filePath = null;
            if (!context.Message.IsPdf && !context.Message.HasError)
            {
                filePath = Path.Combine(this.options.WorkFolder, "output", fileName);
            }
            else if (context.Message.HasError)
            {
                fileName = $"{DateTime.Now:yyyy-MM-dd-hh-mm-ss}-{context.Message.FileName}";
                filePath = Path.Combine(this.options.WorkFolder, "error", fileName);
            }
            else if (context.Message.IsPdf)
            {
                fileName = $"{context.Message.OrderId}.pdf";
                filePath = Path.Combine(this.options.WorkFolder, "output", fileName);
            }

            byte[] buffer = new byte[1024];
            int bytesRead;

            Stream xmlStream = await context.Message.Xml.Value;
            using FileStream fs = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            while ((bytesRead = await xmlStream.ReadAsync(buffer, 0, 1024)) > 0)
            {
                fs.Write(buffer, 0, bytesRead);
            }

            fs.Flush();
        }
    }
}
