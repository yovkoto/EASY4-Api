namespace Light.Easy.Web.IO.Abstractions
{
    using Light.Easy.Web.IO.Domain.Models;
    using System.Threading.Tasks;

    public interface IExchangeService
    {
        Task ImportEmailBlackList(string content, string fileName);

        Task<EmailBlackList> EmailValidator(string email);
    }
}
