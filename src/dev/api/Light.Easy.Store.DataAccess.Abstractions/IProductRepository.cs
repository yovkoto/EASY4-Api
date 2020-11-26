using Light.Easy.Core.DataAccess.Abstractions;
using Light.Easy.Store.Domain;
using System;

namespace Light.Easy.Store.DataAccess.Abstractions
{
    public interface IProductRepository : IReadRepository<Product, int>
    {
    }
}
