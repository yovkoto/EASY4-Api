namespace Light.Easy.Web.Log.Domain
{
    using System;
    using Light.Easy.Domain.Common.Enums;

    public class SentEmailNotificationEntity : LogEntityBase
    {
        public SentEmailNotificationEntity()
        {
            this.Created = DateTime.Now;
        }

        public string Creator { get; set; }

        public DateTime? Created { get; set; }

        public string Email { get; set; }

        public EEmailNotificationType Type { get; set; }

        public string Subject { get; set; }
    }
}
