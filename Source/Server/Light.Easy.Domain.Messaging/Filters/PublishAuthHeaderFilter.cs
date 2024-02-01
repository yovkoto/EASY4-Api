namespace Light.Easy.Domain.Messaging.Filters
{
    using System.Linq;
    using System.Threading.Tasks;
    using GreenPipes;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using MassTransit;

    public class PublishAuthHeaderFilter<T> : IFilter<PublishContext<T>>
        where T : class
    {
        public PublishAuthHeaderFilter()
        {
        }

        public void Probe(ProbeContext context)
        {
            context.CreateFilterScope("publishheader");
        }

        public async Task Send(PublishContext<T> context, IPipe<PublishContext<T>> next)
        {
            if (context.Headers != null)
            {
                var token = context.Headers.Where(x => x.Key == Constants.Security.Token).FirstOrDefault();

                if (!string.IsNullOrEmpty(token.Key))
                {
                    context.Headers.Set(Constants.Security.Token, token.Value);
                }
            }

            await next.Send(context);
        }
    }

    public class SendAuthHeaderFilter<T> : IFilter<SendContext<T>>
        where T : class
    {
        public SendAuthHeaderFilter()
        {
        }

        public void Probe(ProbeContext context)
        {
            context.CreateFilterScope("sendheader");
        }

        public async Task Send(SendContext<T> context, IPipe<SendContext<T>> next)
        {
            if (context.Headers != null)
            {
                var token = context.Headers.Where(x => x.Key == Constants.Security.Token).FirstOrDefault();

                if (!string.IsNullOrEmpty(token.Key))
                {
                    context.Headers.Set(Constants.Security.Token, token.Value);
                }
            }

            await next.Send(context);
        }
    }
}
