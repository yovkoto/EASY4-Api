using Light.Easy.Core.Abstractions;
using Light.Easy.Store.Domain;
using System;

namespace Light.Easy.Store.DataAccess.Abstractions
{
    public interface IProductService : IReadService<Product, int>
    {
    }
}
