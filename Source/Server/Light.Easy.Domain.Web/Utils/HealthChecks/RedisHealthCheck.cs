namespace Light.Easy.Domain.Web.Utils.HealthChecks
{
    using Light.Easy.Domain.Abstractions;
    using Microsoft.Extensions.Diagnostics.HealthChecks;
    using Microsoft.Extensions.Logging;
    using System.Threading;
    using System.Threading.Tasks;

    public class RedisHealthCheck : IHealthCheck
    {
        private readonly ICache cache;
        private readonly ILogger logger;

        public RedisHealthCheck(ICache cache, ILogger<RedisHealthCheck> logger)
        {
            this.cache = cache;
            this.logger = logger;
        }

        public Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            var healthCheckResultHealthy = true;

            try
            {
                // TODO add some check maybe ? set remove object in redis here
            }
            catch (System.Exception ex)
            {
                this.logger.LogError(ex.ToString());
                healthCheckResultHealthy = false;
            }

            if (healthCheckResultHealthy)
            {
                return Task.FromResult(HealthCheckResult.Healthy("Healthy."));
            }

            return Task.FromResult(new HealthCheckResult(context.Registration.FailureStatus, "Unhealthy result."));
        }
    }
}
