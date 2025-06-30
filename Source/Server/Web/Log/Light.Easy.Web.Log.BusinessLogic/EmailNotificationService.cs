namespace Light.Easy.Web.Log.BusinessLogic
{
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using Light.Easy.Web.Log.Domain.Models;
    using MassTransit;
    using MassTransit.Testing;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class EmailNotificationService(IBus bus, ILogger<EmailNotificationService> logger, ISentNotificationEmailRepository sentNotificationEmailRepository) : IEmailNotificationService
    {
        private readonly ISentNotificationEmailRepository sentNotificationEmailRepository = sentNotificationEmailRepository;
        private readonly IBus bus = bus;
        private readonly ILogger<EmailNotificationService> logger = logger;

        public async Task<int> Log(EmailNotificationModel emailModel)
        {
            if (emailModel == null)
            {
                return 0;
            }

            await this.sentNotificationEmailRepository.Add(MappingProfile.MapperInstance.Map<SentEmailNotificationEntity>(emailModel));
            return 1;
        }

        public async Task<int> SendEmailReminders()
        {
            this.logger.LogInformation($"Logger: Email Reminder Process started!");

            // Getting all sent notification emails in the past 7 days
            var sentEmailNotifications = this.sentNotificationEmailRepository
                .Query()
                .Where(x => x.Created >= DateTime.Today.AddDays(-7))
                .GroupBy(x => x.Type)
                .ToDictionary(k => k.Key, v => v.Select(vv => vv.Email).ToList().Distinct());

            // Notify Users
            try
            {
                await this.bus.Publish<INotifyUsersRequest>(new { SentEmailNotifications = sentEmailNotifications });
            }
            catch (Exception e)
            {
                this.logger.LogError(e.ToDetailedString());
                this.logger.LogError(JsonConvert.SerializeObject(sentEmailNotifications));

                throw;
            }

            this.logger.LogInformation($"Logger: Email Reminder Process Ended!");

            return 1;
        }
    }
}
