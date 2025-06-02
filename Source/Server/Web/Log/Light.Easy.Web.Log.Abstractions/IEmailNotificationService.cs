namespace Light.Easy.Web.Log.Abstractions
{
    using Light.Easy.Web.Log.Domain;
    using Light.Easy.Web.Log.Domain.Models;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public interface IEmailNotificationService
    {
        Task<int> Log(EmailNotificationModel email);

        Task<int> SendEmailNotificationReminders();
    }
}
