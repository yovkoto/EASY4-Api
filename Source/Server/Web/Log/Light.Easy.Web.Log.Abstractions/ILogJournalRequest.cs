using Light.Easy.Domain.Messaging.Abstractions;
using Light.Easy.Web.Log.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Log.Abstractions
{
    /// <summary>
    /// interface for bus operation logging a web-request e.g. sys_log_middleware
    /// </summary>
    public interface ILogJournalRequest : ILogRequest
    {
        LogJournal request { get; set; }
    }
}
