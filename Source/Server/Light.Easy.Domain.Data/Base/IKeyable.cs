namespace Light.Easy.Domain.Data.Base
{
    using System;

    public interface IKeyable<T>
    {
        T Key { get; set; }
    }
}
