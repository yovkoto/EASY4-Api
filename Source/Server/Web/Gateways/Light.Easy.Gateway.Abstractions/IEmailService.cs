namespace Light.Easy.Gateway.Abstractions
{
    using Domain.Email;
    using System.Threading.Tasks;

    public interface IEmailService
    {
        Task SendEmailAsync(SendEmailRequest emailModel);
    }
}
