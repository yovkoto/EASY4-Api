namespace Light.Easy.Epos.Web.Messaging.Consumers
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Configuration;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using System;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Xml.Linq;
    using Domain.Xml.Extensions;
    using System.IO;
    using MassTransit;
    using Microsoft.Extensions.DependencyInjection;
    using Light.Easy.Epos.Domain.Messaging;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;

    public class EposCheckHostedService : IHostedService, IDisposable
    {
        static object _lock = new object();

        private readonly ILogger logger;
        private readonly IServiceProvider services;
        private readonly IOptionsMonitor<EposSettings> options;
        private readonly IBus bus;

        private Timer _timer = null!;
        private bool isStarting;

        public EposCheckHostedService(ILogger<EposCheckHostedService> logger, IServiceProvider services, IOptionsMonitor<EposSettings> options, IBus bus)
        {
            this.logger = logger;
            this.services = services;
            this.options = options;
            this.bus = bus;

            options?.OnChange(async (vals) =>
            {
                // fires multiple times but this is not an issue for now

                logger.LogInformation($"Epos Settings have changed");
                await SettingsChanged();
            });
        }

        public async Task StartAsync(CancellationToken stoppingToken)
        {
            await SettingsChanged();
        }

        public Task StopAsync(CancellationToken stoppingToken)
        {
            logger.LogInformation($"{nameof(EposCheckHostedService)} is stopping.");

            _timer?.Change(Timeout.Infinite, 0);

            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }

        private async Task SettingsChanged()
        {
            if (!isStarting)
            {
                isStarting = true;
                if (this.options.CurrentValue.IsMasterNode)
                {
                    _timer?.Change(Timeout.Infinite, 0);

                    _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromSeconds(this.options.CurrentValue.EposDelayCheckResponseSecs));

                    this.logger.LogInformation($"{nameof(EposCheckHostedService)} running.");
                }
                else
                {
                    _timer?.Change(Timeout.Infinite, 0);
                }

                await Task.Delay(10_000);
                isStarting = false;
            }
        }

        private async void DoWork(object state)
        {
            if (this.options.CurrentValue.IsMasterNode)
            {
                this.logger.LogDebug($"Make check to epos");

                using (var scope = this.services.CreateScope())
                {
                    IEposClientService eposClientService = scope.ServiceProvider.GetRequiredService<IEposClientService>();

                    var res = await eposClientService.CheckForResponse();
                    if (res != null && res.Xml != null && res.Xml.Length > 0)
                    {
                        List<string> respIds = new List<string>();

                        var doc = XDocument.Load(res.Xml);
                        var responses = doc.ChunkDocument();

                        for (int i = 0; i < responses.Count; i++)
                        {
                            var resp = responses[i];
                            string orderId = resp.GetOrderIdFromDocument();

                            if (orderId != null)
                            {
                                MemoryStream ms;
                                if (res.IsPdf)
                                {
                                    byte[] pdfBytes = resp.ExtractPdfFromXmlResponse();
                                    ms = new MemoryStream(pdfBytes);
                                }
                                else
                                {
                                    ms = new MemoryStream();
                                    resp.Save(ms);
                                }

                                ms.Seek(0, SeekOrigin.Begin);
                                bool hasError = res.EposServerStatus != 0;
                                this.logger.LogDebug($"Publishing: IsPdf:{res.IsPdf}, HasError:{hasError}, OrderId:{orderId}, RequestFileName:ResponseRequest.xml");

                                string fileName;
                                if (res.IsPdf)
                                {
                                    fileName = $"{orderId}.pdf";
                                }
                                else if (hasError)
                                {
                                    fileName = $"{DateTime.Now.ToString("yyyy-MM-dd-hh-mm-ss")}-{orderId}.xml";
                                }
                                else
                                {
                                    fileName = $"{DateTime.Now.ToString("yyyy-MM-dd-hh-mm-ss")}-ResponseRequest.xml.combined.{i}";
                                }

                                // save to blob based on if is pdf or if it has error or just its output file etc
                                await this.bus.Publish<IBlobFileUploadRequest>(new
                                {
                                    ContainerName = res.IsPdf ? Core.Storage.Azure.Domain.Constants.BlobContainerNames.EposDocs : hasError ? Core.Storage.Azure.Domain.Constants.BlobContainerNames.EposError : Core.Storage.Azure.Domain.Constants.BlobContainerNames.EposOutput,
                                    BlobName = fileName,
                                    ContentType = res.IsPdf ? "application/pdf" : "application/xml",
                                    Data = ms.ToArray()
                                });

                                await this.bus.Publish<IEposOutputMessage>(new
                                {
                                    res.IsPdf,
                                    HasError = hasError,
                                    OrderId = orderId,
                                    FileName = fileName,
                                    Xml = ms
                                });
                            }

                            string respId = resp.GetResponseIdFromDocument();
                            if (respId != null)
                            {
                                respIds.Add(respId);
                            }
                        }

                        if (respIds.Count > 0)
                        {
                            await eposClientService.AckResponses(respIds);
                        }
                    }
                }
            }
        }
    }
}