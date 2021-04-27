namespace Light.Easy.Domain.Messaging.Filters
{
    using GreenPipes;
    using Light.Easy.Domain.Common;
    using MassTransit;
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    //public class PublishAuthHeaderFilter<T> : IFilter<PublishContext<T>> where T : class
    //{
    //    public PublishAuthHeaderFilter()
    //    {
    //    }

    //    public void Probe(ProbeContext context)
    //    {
    //        context.CreateFilterScope("publishheader");
    //    }

    //    public async Task Send(PublishContext<T> context, IPipe<PublishContext<T>> next)
    //    {
    //        var token = context.Headers.Where(x => x.Key == Constants.Security.Token).FirstOrDefault();

    //        if (!string.IsNullOrEmpty(token.Key))
    //            context.Headers.Set(Constants.Security.Token, token.Value);

    //        await next.Send(context);
    //    }
    //}
}
