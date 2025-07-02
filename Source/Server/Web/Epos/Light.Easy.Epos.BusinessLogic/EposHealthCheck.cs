namespace Light.Easy.Epos.BusinessLogic
{
    using Microsoft.Extensions.Diagnostics.HealthChecks;
    using System.Threading;
    using System.Threading.Tasks;

    public class EposHealthCheck : IHealthCheck
    {
        private readonly EposContext eposContext;

        public EposHealthCheck(EposContext eposContext)
        {
            this.eposContext = eposContext;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            if (this.eposContext.Client.IsOk)
            {
                return HealthCheckResult.Healthy("Healthy.");
            }

            return new HealthCheckResult(context.Registration.FailureStatus, $"Down client dead: {this.eposContext.Client.Id}.");
        }
    }
}
