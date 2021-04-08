namespace Light.Easy.Dsl.BusinessLogic
{
    using Light.Easy.Dsl.BusinessLogic.Abstractions;
    using Light.Easy.Dsl.Domain;
    using Microsoft.Extensions.Options;
    using System;
    using System.Threading.Tasks;

    internal class DslService : IDslService, IAvailabilityService
    {
        private readonly IOptionsMonitor<DslSettings> settings;

        public DslService(IOptionsMonitor<DslSettings> settings)
        {
            this.settings = settings;
        }

        public Task GetAvailabilityAsync(string city, string zip, string street) => throw new NotImplementedException(); // TODO
    }
}
