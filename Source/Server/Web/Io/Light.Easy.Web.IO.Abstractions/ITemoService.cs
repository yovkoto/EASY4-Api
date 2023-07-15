namespace Light.Easy.Web.IO.Abstractions
{
    using System.Threading.Tasks;

    public interface ITemoService
    {
        Task<object> ImportUctDialer(string content);

        Task<object> Find(string customerId);
    }
}
