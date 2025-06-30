namespace Light.Easy.Web.Log.Abstractions
{
    using Light.Easy.Web.Log.Domain.Models;
    using System.Threading.Tasks;

    public interface IEmailNotificationHub
    {
        Task EmailNotificationEntityLogged(EmailNotificationModel response);
    }
}
