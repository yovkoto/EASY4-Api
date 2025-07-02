namespace Light.Easy.Web.Log.Abstractions
{
    using Light.Easy.Web.Log.Domain.Models;
    using System.Threading.Tasks;

    public interface IEmailNotificationService
    {
        Task<int> Log(EmailNotificationModel email);

        Task<int> SendEmailReminders();
    }
}
