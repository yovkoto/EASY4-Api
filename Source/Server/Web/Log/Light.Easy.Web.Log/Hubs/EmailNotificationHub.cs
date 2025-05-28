namespace Light.Easy.Web.Log.Hubs
{
    using Light.Easy.Web.Log.Abstractions;
    using Microsoft.AspNetCore.SignalR;

    public class EmailNotificationHub : Hub<IEmailNotificationHub>
    {
    }
}
