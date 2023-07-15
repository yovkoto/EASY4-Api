namespace Light.Easy.Domain.Common.Interfaces
{
    using System;

    public interface IEntityChanged
    {
        public DateTime? Changed { get; set; }
    }

    public interface IEntity
    {
        string GetKey();
    }

    public interface IEntityChangedBy
    {
        public string ChangedBy { get; set; }
    }

    public interface IEntityAuto : IEntityChanged, IEntityChangedBy
    {
    }
}
