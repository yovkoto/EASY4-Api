namespace Light.Easy.Web.IO.Abstractions
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;
    using Light.Easy.Web.IO.Domain.Models;

    public interface IExchangeService
    {
        Task ImportEmailBlackList(string content, string fileName);

        Task<EmailBlackList> EmailValidator(string email);
    }
}
