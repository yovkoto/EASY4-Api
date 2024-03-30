namespace Light.Easy.Epos.BusinessLogic
{
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Microsoft.Extensions.Diagnostics.HealthChecks;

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
