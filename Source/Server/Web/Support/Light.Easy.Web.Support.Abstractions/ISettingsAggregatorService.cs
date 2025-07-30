namespace Light.Easy.Web.Support.Abstractions
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface ISettingsAggregatorService
    {
        Task<Dictionary<string, Dictionary<string, string?>>> GetAllSettingsAsync(
            string? containers = null,
            string? sections = null,
            string? values = null);
    }
}
