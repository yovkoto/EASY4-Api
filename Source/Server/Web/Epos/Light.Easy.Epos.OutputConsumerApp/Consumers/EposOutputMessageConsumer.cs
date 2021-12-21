namespace Light.Easy.Epos.OutputConsumerApp.Consumers
{
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;

    public class EposOutputMessageConsumer : IConsumer<IEposOutputMessage>
    {
        const int BufferSize = 2048;
        private readonly ILogger logger;
        private readonly AppSettings options;

        public EposOutputMessageConsumer(ILogger<EposOutputMessageConsumer> logger, IOptionsMonitor<AppSettings> options)
        {
            this.logger = logger;
            this.options = options.CurrentValue;
        }

        public async Task Consume(ConsumeContext<IEposOutputMessage> context)
        {
            this.logger.LogTrace($"Recieved EposOutputMessage: Error: {context.Message.HasError}, IsPdf: {context.Message.IsPdf}, OrderId: {context.Message.OrderId}");

            string filePath;
            if (context.Message.HasError)
            {
                filePath = Path.Combine(this.options.WorkFolder, "error");
            }
            else
            {
                filePath = Path.Combine(this.options.WorkFolder, "output");
            }

            ConcurrentDictionary<string, bool> filesInFolder = new ConcurrentDictionary<string, bool>(new DirectoryInfo(this.options.WorkFolder).GetFiles().ToDictionary(k => k.Name, v => true));

            string fileName;
            if (context.Message.IsPdf)
            {
                fileName = $"{context.Message.OrderId}.pdf";
            }
            else
            {
                DateTime now = DateTime.Now.AddSeconds(-1);
                do
                {
                    now = now.AddSeconds(1);
                    fileName = $"{now:yyyy-MM-dd-hh-mm-ss-fff}-{context.Message.FileName}";
                } while (filesInFolder.ContainsKey(fileName));

                filesInFolder.TryAdd(fileName, true);
            }

            // append the file name to the path
            filePath = Path.Combine(filePath, fileName);

            using FileStream fs = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            using Stream xmlStream = await context.Message.Xml.Value;

            byte[] buffer = new byte[BufferSize];
            int bytesRead;

            while ((bytesRead = await xmlStream.ReadAsync(buffer, 0, BufferSize)) > 0)
            {
                fs.Write(buffer, 0, bytesRead);
            }

            fs.Flush();
        }
    }
}
