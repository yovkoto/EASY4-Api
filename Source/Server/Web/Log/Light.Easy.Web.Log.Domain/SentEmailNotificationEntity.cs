namespace Light.Easy.Web.Log.Domain
{
    using System;

    public enum ENotificationType
    {
        Undefined = 0,
        PasswordChange = 1,
        UserBlock = 2,
        UserDelete = 4
    }

    public class SentEmailNotificationEntity : LogEntityBase
    {
        public SentEmailNotificationEntity()
        {
            this.Created = DateTime.Now;
        }

        public string Creator { get; set; }

        public DateTime? Created { get; set; }

        public string Email { get; set; }

        public ENotificationType Type { get; set; }

        public string Subject { get; set; }
    }
}
