namespace Light.Easy.Cron.BusinessLogic.Abstractions
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;

    public interface ICronService
    {
        Task<object> StartEVAimport(string token);
        object StartNBAimport();
    }
}
