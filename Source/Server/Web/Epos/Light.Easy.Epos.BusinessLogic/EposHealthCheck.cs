namespace Light.Easy.Epos.BusinessLogic
{
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Microsoft.Extensions.Diagnostics.HealthChecks;
    using Microsoft.Extensions.Logging;

    public class EposHealthCheck : IHealthCheck
    {
        private readonly ILogger logger;
        private readonly IEposLoadService loadService;

        public EposHealthCheck(ILogger logger, IEposLoadService eposLoadService)
        {
            this.logger = logger;
            this.loadService = eposLoadService;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            var eposClientsDown = await this.loadService.GetAllEposClientsDown();
            bool healthCheckResult = eposClientsDown.Count == 0;

            if (healthCheckResult)
            {
                return HealthCheckResult.Healthy("Healthy.");
            }

            // Send an email or notification about the down clients
            var downClientsString = string.Join(", ", eposClientsDown
                .Where(client => client.Value.IsEposClientUp == false)
                .Select(client => client.Value.EposClientName));

            this.logger.LogInformation($"Down EPOS clients number is {eposClientsDown.Count}\n Down EPOS clients names are {downClientsString}");

            return new HealthCheckResult(context.Registration.FailureStatus, $"Unhealthy result. Down EPOS clients: {downClientsString}.");
        }
    }
}
