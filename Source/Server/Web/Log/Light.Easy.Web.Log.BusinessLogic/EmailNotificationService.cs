namespace Light.Easy.Web.Log.BusinessLogic
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using Light.Easy.Web.Log.Domain.Models;
    using Light.Easy.Domain.Common.Enums;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using Microsoft.EntityFrameworkCore;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Gateway.Domain.Email;
    using System.Collections.Generic;
    using Light.Easy.Domain.Data;
    using System.Net;
    using System.Net.Mail;
    using MassTransit.Testing;

    public class EmailNotificationService : IEmailNotificationService
    {
        private readonly ISentNotificationEmailRepository sentNotificationEmailRepository;
        private readonly ILogger logger;
        private readonly IUserRepository userRepository;

        public EmailNotificationService(
            ISentNotificationEmailRepository sentNotificationEmailRepository,
            ILogger logger,
            IUserRepository userRepository)
        {
            this.sentNotificationEmailRepository = sentNotificationEmailRepository;
            this.logger = logger;
            this.userRepository = userRepository;
        }

        public async Task<int> Log(EmailNotificationModel emailModel)
        {
            if (emailModel == null)
            {
                return 0;
            }

            await this.sentNotificationEmailRepository.Add(MappingProfile.MapperInstance.Map<SentEmailNotificationEntity>(emailModel));
            return 1;
        }

        public async Task<int> SendEmailNotificationReminders()
        {
            this.logger.LogInformation($"Logger: Email Notification Reminder Process started!");

            // Getting all sent notification emails in the past 7 days
            var sentNotificationEmailsInLastTenDays = this.sentNotificationEmailRepository
                .Query()
                .Where(x => x.Created >= DateTime.Today.AddDays(-7))
                .GroupBy(x => x.Type)
                .ToDictionary(k => k.Key, v => v.Select(vv => vv.Email).ToList().Distinct());

            foreach (var type in Enum.GetValues(typeof(ENotificationType)))
            {
                // Skipping undefined value
                if ((ENotificationType)type == ENotificationType.Undefined)
                {
                    continue;
                }

                var users = this.GetUsersByNotificationType((ENotificationType)type)
                    .Where(x => !sentNotificationEmailsInLastTenDays.ContainsKey((ENotificationType)type) && !sentNotificationEmailsInLastTenDays[ENotificationType.PasswordChange].Contains(x.Email))
                    .ToList();

                if (users.Count > 0)
                {
                    foreach (var user in users)
                    {
                        SendEmailRequest request = new SendEmailRequest()
                        {
                            EmailType = (ENotificationType)type switch
                            {
                                ENotificationType.PasswordChange => EEmailType.Password7Days,
                                ENotificationType.UserBlock => EEmailType.DeleteUser,
                                ENotificationType.UserDelete => EEmailType.ResetPassword
                            },
                            To = user.Email,
                            Properties = new Dictionary<string, dynamic>
                            {
                                { "Firstname", user.Firstname },
                                { "Username", user.Username },

                            },
                        };

                        // Sending email via gateway/email microservice
                        try
                        {
                            var container = ContainerContext.Current.Configuration.GetContainer(Constants.Containers.Gateway);

                            var res = NetHelper.Run(new NetRequest()
                            {
                                Url = NetPath.Combine(container.Url, "/email"),
                                Method = System.Net.Http.HttpMethod.Post,
                                Data = request,
                                Headers = EasyPrincipal.GetAuthorization(EasyPrincipal.GetSystem())
                            });

                            if (res.StatusCode == HttpStatusCode.OK)
                            {
                                var sentMessage = JsonConvert.DeserializeObject<MailMessage>(res.Raw);
                                var emailNotificationLogModel = new EmailNotificationModel()
                                {
                                    Creator = Constants.Users.UserSystem,
                                    Email = user.Email,
                                    Subject = sentMessage.Subject,
                                    Type = (ENotificationType)type
                                };

                                // Logging into the DB
                                await this.Log(emailNotificationLogModel);
                            }
                        }
                        catch (Exception e)
                        {
                            this.logger.LogError(e.ToDetailedString());
                            this.logger.LogError(JsonConvert.SerializeObject(request));

                            return 0;
                        }
                    }
                }
            }

            this.logger.LogInformation($"Logger: Email Notification Reminder Process Ended!");

            return 1;
        }

        private IQueryable<User> GetUsersByNotificationType(ENotificationType type)
        {
            var query = this.userRepository.Query();

            switch (type)
            {
                // User password expires after 7 days
                case ENotificationType.PasswordChange:
                    query = query.Where(x => x.Status == EUserStatus.active && x.PwChangedDate == DateTime.Today.AddDays(-23));
                    break;

                // User will be blocked after 7 days
                case ENotificationType.UserBlock:
                    query = query.Where(x => x.LastLoginDate == DateTime.Today.AddDays(-83));
                    break;

                // User is deleted after being inactive for more than 90 days
                case ENotificationType.UserDelete:
                    query = query.Where(x => x.LastLoginDate >= DateTime.Today.AddDays(-90));
                    break;
            }

            return query;
        }
    }
}
