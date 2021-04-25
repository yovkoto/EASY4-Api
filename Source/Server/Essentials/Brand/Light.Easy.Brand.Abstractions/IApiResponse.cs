namespace Light.Easy.Brand.Abstractions
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Models;

    public interface IApiResponse<T>
    {
        T Data { get; set; }

        ApiError Error { get; set; }

        bool Ok { get; set; }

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
