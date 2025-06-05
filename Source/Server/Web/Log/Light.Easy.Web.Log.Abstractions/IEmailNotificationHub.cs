namespace Light.Easy.Web.Log.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Web.Log.Domain.Models;

    public interface IEmailNotificationHub
    {
        Task EmailNotificationEntityLogged(EmailNotificationModel response);
    }
}
