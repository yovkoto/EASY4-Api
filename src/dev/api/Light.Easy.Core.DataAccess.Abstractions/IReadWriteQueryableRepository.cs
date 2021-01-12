namespace Light.Easy.Core.DataAccess.Abstractions
{
    using System.Linq;
    public interface IReadWriteQueryableRepository<TEntity, TKey> : IReadWriteRepository<TEntity, TKey>
    {
        IQueryable<TEntity> Query();

        //void RemoveRange(IEnumerable<TEntity> entities);
    }
}
