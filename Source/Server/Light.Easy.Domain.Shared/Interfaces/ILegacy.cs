namespace Light.Easy.Domain.Shared.Interfaces
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public interface ILegacy
    {
    }

    public interface ILegacyRequest
    {
        string Data { get; set; }
    }

    public interface ILegacyResponse
    {
        //ILegacyData Data { get; set; }
        void Set(string value);

        string Get();
    }

    public interface ILegacyData
    {
        string Raw { get; set; }
    }
}
