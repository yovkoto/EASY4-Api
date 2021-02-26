using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Abstractions
{
    public interface ICache
    {
        T GetObject<T>(string key);

        T GetObject<T>(ICacheable item);

        void SetObject<T>(string key, T item);
    }

    public interface ICacheable
    { 
        string key { get; }
    }
}
