namespace Light.Easy.Epos.BusinessLogic
{
    using Easy.Domain.Abstractions;
    using Easy.Domain.Common.Enums;
    using Gateway.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Gateway.Domain.Email;
    using MassTransit;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using Timer = System.Threading.Timer;

    public class EposReportingService(IBus bus, ICache cache, EposContext eposContext, ILogger<EposReportingService> logger)
        : IHostedService, IDisposable
    {
        private Timer timer;
        private readonly TimeSpan period = TimeSpan.FromHours(1);
        private readonly EposContext eposContext = eposContext;

        public Task StartAsync(CancellationToken cancellationToken)
        {
            logger.LogInformation("Epos Hosted Service is starting.");

            var initialDelay = TimeSpan.Zero;
            var fifteenMinutesPeriod = TimeSpan.FromMinutes(10);

            timer = new Timer(DoWork, null, initialDelay, fifteenMinutesPeriod);

            return Task.CompletedTask;
        }

        private void DoWork(object state)
        {
            logger.LogInformation("EPOS Hosted Service is working.");

            var eposClients = cache.HashGetAllAsync<EposClient>($"{ContainerContext.Current.Configuration.AppKey}-clients").Result;

            List<object> machines = [];
            bool sendEmail = false;
            foreach (EposClient eposClient in eposClients.Values)
            {
                if (!eposClient.IsOk || eposClient.IsDead)
                {
                    sendEmail = true;
                }
                machines.Add(new
                {
                    Color = eposClient.IsOk ? "green" : "red",
                    MachineId = eposClient.MachineId,
                    LastRequest = eposClient.LastRequest,
                    LastResponse = eposClient.LastResponse,
                    IsOk = eposClient.IsOk,
                    Failed = eposClient.Stat.Failed,
                    Rejected = eposClient.Stat.Rejected,
                });
            }

            if (sendEmail)
            {
                bus.Publish(new EmailSenderMessageRequest
                {
                    EmailRequest = new SendEmailRequest()
                    {
                        EmailType = EEmailType.LoadBalancerWarning,
                        To = "dev@lightds.de",
                        Properties = new Dictionary<string, dynamic>
                        {
                            {"title", "Email for EPOS instances"},
                            {"machines", machines}
                        }
                    }
                });
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            logger.LogInformation("Epos Hosted Service is stopping.");
            timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }

        public void Dispose() => timer?.Dispose();
    }
}
