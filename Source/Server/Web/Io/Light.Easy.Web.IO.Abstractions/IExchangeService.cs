namespace Light.Easy.Web.IO.Abstractions
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;

    public interface IExchangeService
    {
        Task ImportEmailBlackList(string content, string fileName);

        Task<string> EmailValidator(string email);
    }
}
