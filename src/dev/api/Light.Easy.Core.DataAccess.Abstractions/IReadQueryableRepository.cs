using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Light.Easy.Core.DataAccess.Abstractions
{
    public interface IReadQueryableRepository<TEntity, TKey> : IReadRepository<TEntity, TKey>
    {
        IQueryable<TEntity> Query();
    }
}
