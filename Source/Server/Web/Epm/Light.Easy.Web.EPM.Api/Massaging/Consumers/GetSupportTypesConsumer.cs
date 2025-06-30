namespace Light.Easy.Web.EPM.Api.Massaging.Consumers
{
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using MassTransit;
    using System.Linq;
    using System.Threading.Tasks;

    public class GetSupportTypesConsumerrDefinition : BaseConsumerDefinition<GetSupportTypesConsumer>
    {
        public GetSupportTypesConsumerrDefinition()
            : base("get-support-types-epm")
        {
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
            // try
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
