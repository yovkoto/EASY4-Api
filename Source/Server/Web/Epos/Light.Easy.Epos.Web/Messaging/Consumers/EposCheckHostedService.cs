namespace Light.Easy.Epos.Web.Messaging.Consumers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Net.Http;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Xml.Linq;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain;
    using Light.Easy.Essentials.Epos.BusinessLogic.Extensions;
    using Light.Easy.Essentials.Epos.Domain.Web;
    using MassTransit;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

    public class EposCheckHostedService : IHostedService
    {
        private const int MaxRetryCounter = 2;
        private const int RetryTimeoutSecs = 2;

        private readonly ILogger logger;
        private readonly IServiceProvider services;
        private readonly IBus bus;
        private EposContext context;

        public EposCheckHostedService(
            ILogger<EposCheckHostedService> logger,
            IServiceProvider services,
            IBus bus)
        {
            this.logger = logger;
            this.services = services;
            this.bus = bus;
        }

        /// <summary>
        /// Context created on demand. Not possible to dependencyinject since Service activated in StartupBase.
        /// </summary>
        private EposContext EposContext
        {
            get
            {
                if (this.context == null)
                {
                    using (var scope = this.services.CreateScope())
                    {
                        this.context = scope.ServiceProvider.GetRequiredService<EposContext>();
                    }
                }

                return this.context;
            }
        }

        public Task StartAsync(CancellationToken stoppingToken)
        {
            return Task.Run(this.DoWork, stoppingToken);
        }

        public Task StopAsync(CancellationToken stoppingToken)
        {
            this.logger.LogInformation($"{nameof(EposCheckHostedService)} is stopping.");

            return Task.CompletedTask;
        }

        private async void DoWork()
        {
            this.logger.LogInformation($"DoWork called with: {this.EposContext.Settings.EposDelayCheckResponseSecs} interval; IP: {this.EposContext.Settings.ClientIp} MAC: {this.EposContext.Settings.ClientMacAddress}");

            var watch = new System.Diagnostics.Stopwatch();

            int currentRetry = 0;

            while (!this.EposContext.Client.IsDead)
            {
                watch.Restart();

                this.logger.LogDebug("Make check to epos");

                using (var scope = this.services.CreateScope())
                {
                    IEposClientService eposClientService = scope.ServiceProvider.GetRequiredService<IEposClientService>();

                    EposResponse<Stream> res = null;

                    try
                    {
                        res = await eposClientService.CheckForResponse();

                        currentRetry = 0;
                    }
                    catch (TaskCanceledException ex) // vpn down
                    {
                        currentRetry++;

                        Thread.Sleep(RetryTimeoutSecs * 1000); // wait some timeout -> maybe vpn is re-connecting at this time

                        if (currentRetry > MaxRetryCounter)
                        {
                            this.logger.LogWarning("Failed to check for epos response: {Exception}", ex);

                            await Task.Delay(Constants.EposDelay);

                            // 2024-04-01 sm: disabled since local no vpn at all.
                            // await this.EposContext.AppendStatusAsync(Easy.Domain.Common.Enums.EServiceStatus.Blocked, true);
                        }
                    }
                    catch (Exception ex)
                    {
                        this.logger.LogWarning("Failed to check for epos response: {Exception}", ex);

                        await Task.Delay(Light.Easy.Epos.Domain.Constants.EposDelay);
                    }

                    if (res != null && res.Xml != null)
                    {
                        await eposClientService.ProcessAnswer(res, true);
                    }
                }

                watch.Stop();

                int elapsedMs = (int)watch.ElapsedMilliseconds;

                int eposDelayMs = this.GetPeriod() * 1000;

                if (elapsedMs < eposDelayMs)
                {
                    Thread.Sleep(eposDelayMs - elapsedMs);
                }
            }

            this.logger.LogWarning("Exit DoWork");
        }

        private int GetPeriod()
        {
            // slow processing end at this time.
            int endHour = 7;

            if (this.context.Settings.EposDelayNightlyCheckResponseSecs.HasValue)
            {
                if (DateTime.Now.Hour < endHour)
                {
                    return this.context.Settings.EposDelayNightlyCheckResponseSecs.Value;
                }
            }

            // default timeout.
            return this.context.Settings.EposDelayCheckResponseSecs;
        }
    }
}