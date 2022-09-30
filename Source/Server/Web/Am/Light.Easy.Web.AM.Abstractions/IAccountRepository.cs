using Light.Easy.Domain.DataAccess.Abstractions;
using Light.Easy.Web.Am.Domain;
using Light.Easy.Web.Am.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Am.Abstractions
{
    public interface IAccountRepository : IReadWriteRepository<Account>
    {
    }
}
