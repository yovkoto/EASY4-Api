namespace Light.Easy.Maps.Api.Messaging.Consumers
{
    using Light.Easy.Maps.BusinessLogic.Abstractions;
    using Light.Easy.Maps.Domain.Messaging;
    using MassTransit;
    using System.Threading.Tasks;

    public class AutocompleteRequestConsumer : IConsumer<AutocompleteRequest>
    {
        private IAutocompleteService autocompleteService;

        public AutocompleteRequestConsumer(IAutocompleteService autocompleteService)
        {
            this.autocompleteService = autocompleteService;
        }

        public async Task Consume(ConsumeContext<AutocompleteRequest> context)
        {
            await context.RespondAsync(await this.autocompleteService.FindAddress(context.Message));
        }
    }
}
