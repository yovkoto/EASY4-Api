namespace Light.Easy.Domain.Shared.Models.Base
{
    using System;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Shared.Error;
    using MongoDB.Bson.Serialization.Attributes;
    using Newtonsoft.Json;

    /// <summary>
    /// Id + Name model.
    /// </summary>
    /// <typeparam name="T">Represents the type of the Id property.</typeparam>
    public class BaseModel<T> : IHasId
    {
        public T Id { get; set; }

        public string Name { get; set; }

        public object GetId() => this.Id == null ? null : this.Id.ToString();
    }

    public class BaseModelWithError<T> : BaseModel<T>, IHasError
    {
        public ApiError Error { get; set; }
    }

    public interface IHasError
    {
        ApiError Error { get; }
    }

    /// <summary>
    /// Response model for all long running tasks which are issued by a OperaitonContext.
    /// </summary>
    public class OperationContextResponse : BaseModel<Guid>
    {
        public OperationContextResponse(Guid id)
        {
            this.Id = id;
        }
    }
}
