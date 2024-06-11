namespace Light.Easy.Epos.BusinessLogic
{
    using Gateway.Abstractions;
    using MassTransit;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Threading;
    using System.Threading.Tasks;
    using Timer = System.Threading.Timer;

    public class EposReportingService : IHostedService, IDisposable
    {
        private readonly ILogger<EposReportingService> _logger;
        private Timer timer;
        private readonly TimeSpan period = TimeSpan.FromHours(1); 
        private readonly IBus bus;
        private readonly EposContext eposContext;

        public EposReportingService(IBus bus, EposContext eposContext, ILogger<EposReportingService> logger)
        {
            this.bus = bus;
            this.eposContext = eposContext;
            _logger = logger;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Hourly Hosted Service is starting.");

            // Calculate initial delay to run at the top of the next hour
            var now = DateTime.Now;
            var nextHour = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0).AddHours(1);
            var initialDelay = nextHour - now;

            timer = new Timer(DoWork, null, initialDelay, period);

            return Task.CompletedTask;
        }

        private void DoWork(object state)
        {
            _logger.LogInformation("Hourly Hosted Service is working.");
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Hourly Hosted Service is stopping.");
            timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }

        public void Dispose() => timer?.Dispose();  
    }
}
