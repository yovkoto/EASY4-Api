using Light.Easy.Domain.Abstractions;
using Light.Easy.Web.Am.Domain;
using Light.Easy.Web.Am.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Light.Easy.Web.Am.Abstractions
{
    public interface IAccountService : IReadWriteService<Account>
    {
        Task<AccountRmsResponse> CheckRms(string id);
    }
}
