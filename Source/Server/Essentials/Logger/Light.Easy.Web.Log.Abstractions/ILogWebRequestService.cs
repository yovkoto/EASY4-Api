using Light.Easy.Domain.DataAccess.Abstractions;
using Light.Easy.Web.Log.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Log.Abstractions
{
    public interface ILogWebRequestService : IReadWriteRepository<LogWebRequest, int>
    {
    }
}
