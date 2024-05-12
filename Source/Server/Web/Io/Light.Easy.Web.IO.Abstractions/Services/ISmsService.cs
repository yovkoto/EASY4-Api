namespace Light.Easy.Web.IO.Abstractions.Services
{
    using System.Threading.Tasks;

    public interface ISmsService
    {
        Task Send(string reciever, string text);
    }
}
