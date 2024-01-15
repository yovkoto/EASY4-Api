namespace Light.Easy.Gateway.Api.Hubs
{
    using System;
    using Light.Easy.Domain.Common;
    using Microsoft.AspNetCore.Authorization;

    [Authorize]
    public class DefConHub : BaseHub
    {
        public DefConHub(IServiceProvider services)
            : base(services)
        {
        }

        public override object GetId() => Constants.Hubs.Portal;
    }
}
