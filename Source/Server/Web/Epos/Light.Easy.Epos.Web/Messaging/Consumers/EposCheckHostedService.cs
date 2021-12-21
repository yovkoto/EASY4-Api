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

    public class EposCheckHostedService : IHostedService, IDisposable
    {
        static object _lock = new object();
        private bool _running = false;

        private readonly ILogger logger;
        private readonly IServiceProvider services;
        private readonly IOptionsMonitor<EposSettings> options;
        private readonly IBus bus;

        private Timer _timer = null!;

        public EposCheckHostedService(ILogger<EposCheckHostedService> logger, IServiceProvider services, IOptionsMonitor<EposSettings> options, IBus bus)
        {
            this.logger = logger;
            this.services = services;
            this.options = options;
            this.bus = bus;
            options.OnChange((vals) =>
            {
                // TODO fires multiple times but this is not an issue for now
                lock (_lock)
                {
                    logger.LogInformation($"Epos Settings have changed");
                    if (_running)
                    {
                        this.logger.LogWarning("Updating timer for epos check");
                        if (this._timer != null)
                        {
                            _timer?.Change(100, vals.EposDelayCheckResponseSecs * 1000);
                        }
                    }
                }
            });
        }

        public Task StartAsync(CancellationToken stoppingToken)
        {
            using (var scope = this.services.CreateScope())
            {
                ICache cache = scope.ServiceProvider.GetRequiredService<ICache>();
                lock (_lock)
                {
                    if (cache.GetObjectAsync<bool>(Domain.Constants.Cache.EposCheckResponseRunningKey).Result)
                    {
                        // we dont start multiple instances of this service cause we will do DDOS
                    }
                    else
                    {
                        cache.SetObjectAsync(Domain.Constants.Cache.EposCheckResponseRunningKey, true).Wait();
                        this._running = true;

                        _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromSeconds(options.CurrentValue.EposDelayCheckResponseSecs));

                        this.logger.LogInformation($"{nameof(EposCheckHostedService)} running.");
                    }
                }

                return Task.CompletedTask;
            }
        }

        private async void DoWork(object state)
        {
            this.logger.LogDebug($"Make check to epos");

            using (var scope = this.services.CreateScope())
            {
                ICache cache = scope.ServiceProvider.GetRequiredService<ICache>();
                IEposClientService eposClientService = scope.ServiceProvider.GetRequiredService<IEposClientService>();

                var res = await eposClientService.CheckForResponse();
                if (res != null && res.Xml != null && res.Xml.Length > 0)
                {
                    List<string> respIds = new List<string>();

                    var doc = XDocument.Load(res.Xml);
                    var responses = doc.ChunkDocument();

                    foreach (var resp in responses)
                    {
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

                            this.logger.LogDebug($"Publishing: IsPdf:{res.IsPdf}, HasError:{res.EposServerStatus != 0}, OrderId:{orderId}, FileName:ResponseRequest.xml");

                            await bus.Publish<IEposOutputMessage>(new
                            {
                                res.IsPdf,
                                HasError = res.EposServerStatus != 0,
                                OrderId = orderId,
                                FileName = "ResponseRequest.xml",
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

        public Task StopAsync(CancellationToken stoppingToken)
        {
            logger.LogInformation($"{nameof(EposCheckHostedService)} is stopping.");

            _timer?.Change(Timeout.Infinite, 0);

            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _timer?.Dispose();
            TryReleaseRedisLock();
            _running = false;
        }

        private async void TryReleaseRedisLock()
        {
            if (_running)
            {
                using (var scope = this.services.CreateScope())
                {
                    ICache cache = scope.ServiceProvider.GetRequiredService<ICache>();

                    await cache.RemoveAsync(Domain.Constants.Cache.EposCheckResponseRunningKey);
                }
            }
        }
    }
}