namespace Light.Easy.Brand.Abstractions
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Models;

    public interface IApiResponse<T>
    {
        T data { get; set; }

        ApiError error { get; set; }

        bool ok { get; set; }

        Dictionary<string, string> headers { get; set; }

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
