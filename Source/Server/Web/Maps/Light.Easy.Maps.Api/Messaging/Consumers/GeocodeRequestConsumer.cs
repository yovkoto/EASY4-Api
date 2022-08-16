namespace Light.Easy.Maps.Api.Messaging.Consumers
{
    using Light.Easy.Maps.BusinessLogic.Abstractions;
    using Light.Easy.Maps.Domain.Messaging;
    using MassTransit;
    using System.Threading.Tasks;

    public class GeocodeRequestConsumer : IConsumer<GeocodeRequest>
    {
        private IGeocodeService geocodeService;

        public GeocodeRequestConsumer(IGeocodeService geocodeService)
        {
            this.geocodeService = geocodeService;
        }

        public async Task Consume(ConsumeContext<GeocodeRequest> context)
        {
            await context.RespondAsync(await this.geocodeService.GeocodeAddress(context.Message));
        }
    }
}
