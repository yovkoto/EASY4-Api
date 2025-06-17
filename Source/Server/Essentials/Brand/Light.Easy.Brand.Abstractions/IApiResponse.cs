namespace Light.Easy.Brand.Abstractions
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Common.Utils;

    public delegate void ProcessCustomResponseDelegate(IApiRequest apiRequest);

    public interface IApiResponse<T>
        where T : class, new()
    {
        T Data { get; set; }

        ApiError? Error { get; set; }

        bool Ok { get; set; }

        NetResult Result { get; set; }

        Dictionary<string, string> Headers { get; set; }

        string GetHeaders();
    }

    /// <summary>
    /// In case of fully overriding the simple deserialization to a DTO, define
    /// methods based on Http Status Codes in the exposed dictionary.
    /// </summary>
    public interface IHasCustomResponseProcessing
    {
        Dictionary<HttpStatusCode, ProcessCustomResponseDelegate> CustomProcessors { get; }
    }

    /// <summary>
    /// Will be used to apply auto modifications after an api call.
    /// </summary>
    public interface IApiAfterApply
    {
        void ApplyAfter(IApiRequest request);
    }

    /// <summary>
    /// Will be used to skip direct DeserializeObject by type in some funky cases
    /// like in otelo api where we have different structures of api responses.
    /// </summary>
    public interface IApiSkipDirectTypeSer
    {
    }
}
