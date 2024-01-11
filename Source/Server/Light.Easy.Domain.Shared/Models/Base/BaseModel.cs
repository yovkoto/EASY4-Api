namespace Light.Easy.Domain.Shared.Models.Base
{
    using System;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Shared.Error;

    /// <summary>
    /// Id + Name model.
    /// </summary>
    /// <typeparam name="T">Represents the type of the Id property.</typeparam>
    public class BaseModel<T>
    {
        public T Id { get; set; }

        public string Name { get; set; }
    }

    public class BaseModelWithError<T> : BaseModel<T>
    {
        public EasyException Error { get; set; }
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
