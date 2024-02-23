namespace Light.Easy.Epos.BusinessLogic
{
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Microsoft.Extensions.Diagnostics.HealthChecks;

    public class EposHealthCheck : IHealthCheck
    {
        private readonly IEposLoadService loadService;

        public EposHealthCheck(IEposLoadService eposLoadService)
        {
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

            return new HealthCheckResult(context.Registration.FailureStatus, $"Unhealthy result. Down EPOS clients: {downClientsString}.");
        }
    }
}
