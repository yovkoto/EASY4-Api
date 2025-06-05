namespace Light.Easy.Web.Log.Domain.Models
{
    using System;
    using Light.Easy.Domain.Common.Interfaces;

    public class EmailNotificationModel : IAutoValidate
    {
        public string Creator { get; set; }

        public DateTime? Created { get; set; }

        public string Email { get; set; }

        public ENotificationType Type { get; set; }

        public string Subject { get; set; }
    }
}
