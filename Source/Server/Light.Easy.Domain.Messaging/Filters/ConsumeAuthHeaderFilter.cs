namespace Light.Easy.Domain.Messaging.Filters
{
    using System;
    using System.Threading.Tasks;
    using GreenPipes;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using MassTransit;
    using Microsoft.Extensions.Logging;

    public class ConsumeAuthHeaderFilter<T> : IFilter<ConsumeContext<T>>
        where T : class
    {
        private readonly ILogger<ConsumeAuthHeaderFilter<T>> logger;
        private readonly IServiceProvider serviceProvider;

        public ConsumeAuthHeaderFilter(ILogger<ConsumeAuthHeaderFilter<T>> logger, IServiceProvider serviceProvider)
        {
            this.logger = logger;

            this.serviceProvider = serviceProvider;
        }

        public void Probe(ProbeContext context)
        {
            //context.CreateFilterScope("contextheader");
            context.CreateScope(nameof(ConsumeAuthHeaderFilter<T>));
        }

        /// <summary>
        /// Will work only for objects implementing <see cref="IHasPrincipal"/>.
        /// </summary>
        /// <param name="context">Consume context.</param>
        /// <param name="next">Pippline ref.</param>
        /// <returns><see cref="Task"/>.</returns>
        public async Task Send(ConsumeContext<T> context, IPipe<ConsumeContext<T>> next)
        {
            var t = context != null && context.Headers != null ? context.Headers.Get<string>(Constants.Security.Token) : null;

            if (t != default)
            {
                if (context.Message != null)
                {
                    var o = context.Message as IHasPrincipal;

                    if (o != null && o.Principal == null)
                    {
                        o.Principal = EasyPrincipal.FromToken(t);
                    }
                }
            }

            await next.Send(context);
        }
    }
}
