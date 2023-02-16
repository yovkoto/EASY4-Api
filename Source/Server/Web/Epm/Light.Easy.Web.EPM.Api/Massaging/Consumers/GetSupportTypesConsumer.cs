namespace Light.Easy.Web.EPM.Api.Massaging.Consumers
{
    using GreenPipes;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class GetSupportTypesConsumerrDefinition : MassTransit.Definition.ConsumerDefinition<GetSupportTypesConsumer>
    {
        const int RetryCount = 3;
        const int RetryInterval = 3_000;
        const int ThreadsCount = 3;

        public GetSupportTypesConsumerrDefinition()
        {
            EndpointName = "get-support-types-epm";
            ConcurrentMessageLimit = ThreadsCount;
        }

        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<GetSupportTypesConsumer> consumerConfigurator)
        {
            endpointConfigurator.UseMessageRetry(r => r.Interval(RetryCount, RetryInterval));
            base.ConfigureConsumer(endpointConfigurator, consumerConfigurator);
        }
    }

    public class GetSupportTypesConsumer : IConsumer<GetTypesRequest>
    {
        private readonly IProductService productService;

        public GetSupportTypesConsumer(IProductService productService)
        {
            this.productService = productService;
        }

        public async Task Consume(ConsumeContext<GetTypesRequest> context)
        {
            //  try
            //  {
            var res = this.productService.GetPropertyTypes();
            // }
            //  catch (Exception e)
            //  {
            //   throw new EasyException(ErrorCodes.Container.Epm.GetTypesFailed);
            // }

            await context.RespondAsync<IGetSupportTypesResponse>(new
            {
                context.Message.CorrelationId,
                ResponseTypeFromService = new GetTypesResponse
                {
                    PropertyType = res.Select(x => new Easy.Domain.Shared.Models.ListBase<int>() { Id = x.Id, Name = x.Name })
                }
            });
        }
    }
}
