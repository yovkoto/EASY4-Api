namespace Light.Easy.Domain.Common.Interfaces
{
    using System;

    public interface IHasKid
    {
        Guid? Kid { get; set; }
    }
}
