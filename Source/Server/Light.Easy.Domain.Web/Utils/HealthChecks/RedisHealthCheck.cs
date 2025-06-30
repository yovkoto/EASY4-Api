namespace Light.Easy.Domain.Web.Utils.HealthChecks
{
    using Light.Easy.Domain.Abstractions;
    using Microsoft.Extensions.Diagnostics.HealthChecks;
    using Microsoft.Extensions.Logging;
    using System;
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

        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            var healthCheckResultHealthy = true;

            try
            {
                string id = Guid.NewGuid().ToString();
                await this.cache.SetObjectAsync(id, 1, 1);
                await this.cache.RemoveAsync(id);
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex.ToString());
                healthCheckResultHealthy = false;
            }

            if (healthCheckResultHealthy)
            {
                return HealthCheckResult.Healthy("Healthy.");
            }

            return new HealthCheckResult(context.Registration.FailureStatus, "Unhealthy result.");
        }
    }
}
