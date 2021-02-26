namespace Light.Easy.Core.Api.Models
{
    using System;

    public interface BaseResult // TODO if you don't like it, refactored  it !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
    {
        string Version { get; }

        Guid ContainerId { get; }

        object? Data { get; }

        object? Error { get; }
    }
}
