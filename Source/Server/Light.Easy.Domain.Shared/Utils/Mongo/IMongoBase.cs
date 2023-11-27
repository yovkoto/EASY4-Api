namespace Light.Easy.Domain.Shared.Utils.Mongo
{
    using System;
    using Light.Easy.Domain.Common.Interfaces;

    public interface IMongoBase : IHasId
    {
        string Id { get; set; }

        string Username { get; set; }

        DateTime Timestamp { get; set; }

        object Data { get; set; }

        void Apply<TSource, TTarget>(TSource source, TTarget target);
    }
}
