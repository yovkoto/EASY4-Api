namespace Light.Easy.Gateway.Api.Hubs
{
    using Easy.Domain.Security;
    using Microsoft.AspNetCore.Authorization;

    [Authorize]
    public class DefConHub : BaseHub
    {
    }
}
