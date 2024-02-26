namespace Light.Easy.Web.Log.Abstractions
{
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Log.Domain;

    // todo (sm 2024-02-04) no more stored indb remove repo.
    /// <summary>
    /// interface for bus operation logging a web-request e.g. sys_log_middleware.
    /// </summary>
    public interface ILogWebRequest : ILogRequest
    {
        LogWebRequest request { get; set; }
    }
}
