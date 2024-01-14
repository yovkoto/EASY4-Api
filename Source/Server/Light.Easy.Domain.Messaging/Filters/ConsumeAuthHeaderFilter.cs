namespace Light.Easy.Domain.Messaging.Filters
{
    using System.Threading.Tasks;
    using GreenPipes;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using MassTransit;

    public class ConsumeAuthHeaderFilter<T> : IFilter<ConsumeContext<T>>
        where T : class
    {
        public ConsumeAuthHeaderFilter()
        {

        }

        public void Probe(ProbeContext context)
        {
            context.CreateFilterScope("contextheader");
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
