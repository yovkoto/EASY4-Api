namespace Light.Easy.Brand.Abstractions
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Shared.Utils;

    public interface IApiResponse<T>
        where T : class, new()
    {
        T Data { get; set; }

        ApiError Error { get; set; }

        bool Ok { get; set; }

        NetResult Result { get; set; }

        Dictionary<string, string> Headers { get; set; }

        string GetHeaders();
    }

    /// <summary>
    /// Will be used to apply auto modifications after an api call
    /// </summary>
    public interface IApiAfterApply
    {
        void ApplyAfter(IApiRequest request);
    }
}
