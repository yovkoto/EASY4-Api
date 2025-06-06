namespace Light.Easy.Web.Log.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Web.Log.Domain.Models;

    public interface IEmailNotificationService
    {
        Task<int> Log(EmailNotificationModel email);

        Task<int> SendEmailReminders();
    }
}
