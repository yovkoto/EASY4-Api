namespace Light.Easy.Web.AM.Api.Messaging
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Web.AM.Abstractions;
    using MassTransit;
    using Microsoft.Extensions.Logging;

    public class NotifyUsersConsumer : IConsumer<INotifyUsersRequest>
    {
        private readonly ILogger<NotifyUsersConsumer> logger;
        private readonly IUserService userService;

        public NotifyUsersConsumer(
            ILogger<NotifyUsersConsumer> logger,
            IUserService userService)
        {
            this.logger = logger;
            this.userService = userService;
        }

        public async Task Consume(ConsumeContext<INotifyUsersRequest> context)
        {
            await this.userService.SendEmailNotifications(context.Message.SentEmailNotifications);
        }
    }
}
