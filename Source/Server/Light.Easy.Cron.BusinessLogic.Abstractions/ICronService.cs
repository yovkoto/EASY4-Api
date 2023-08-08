namespace Light.Easy.Cron.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;

    public interface ICronService
    {
        Task<object> StartEVAimport(string token);

        object StartNBAimport();

        void ResetDealers();
    }
}
