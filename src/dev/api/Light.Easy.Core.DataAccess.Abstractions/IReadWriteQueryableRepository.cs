using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Light.Easy.Core.DataAccess.Abstractions
{
    public interface IReadWriteQueryableRepository<TEntity, TKey> : IReadWriteRepository<TEntity, TKey>
    {
        IQueryable<TEntity> Query();

        //void RemoveRange(IEnumerable<TEntity> entities);
    }
}
