namespace Light.Easy.Cron.BusinessLogic.Abstractions
{
    using Light.Easy.Cache.Domain;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface ICronService
    {
        Task<object> StartEVAimport(string token);
        object StartNBAimport();
        void ResetDealers();
    }
}
