using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Messaging.Abstractions
{
    /// <summary>
    /// Interface to issue an bus-request for the logger.essential
    /// </summary>
    public interface ILogRequest
    {
    }

    /// <summary>
    /// interface for bus operation logging a web-request e.g. sys_log_middleware
    /// </summary>
    public interface ILogWebRequest : ILogRequest { 
    
    }
}
