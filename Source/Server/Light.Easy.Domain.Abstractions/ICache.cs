using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Abstractions
{
    public interface ICache
    {
    }

    public interface ICachable
    { 
        string key { get; }
    }
}
