namespace Light.Easy.Web.Log.BusinessLogic
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using Light.Easy.Web.Log.Domain.Models;

    public class EmailNotificationService : IEmailNotificationService
    {
        private readonly ISentNotificationEmailRepository sentNotificationEmailRepository;

        public EmailNotificationService(
            ISentNotificationEmailRepository sentNotificationEmailRepository)
        {
            this.sentNotificationEmailRepository = sentNotificationEmailRepository;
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

    }
}
