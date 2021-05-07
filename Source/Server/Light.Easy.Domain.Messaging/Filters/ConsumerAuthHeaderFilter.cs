namespace Light.Easy.Domain.Messaging.Filters
{
    using GreenPipes;
    using MassTransit;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;

    //public class ConsumerAuthHeaderFilter<T> : IFilter<ConsumeContext<T>> where T : class
    //{
    //    public ConsumerAuthHeaderFilter()
    //    {
    //    }

    //    public void Probe(ProbeContext context)
    //    {
    //        context.CreateFilterScope("contextheader");
    //    }

    //    public async Task Send(ConsumeContext<T> context, IPipe<ConsumeContext<T>> next)
    //    {
    //        var t = context != null && context.Headers != null ? context.Headers.Get<string>(Constants.Security.Token) : null;

    //        if (t != default)
    //        {

    //        }

    //        await next.Send(context);
    //    }
    //}
}
