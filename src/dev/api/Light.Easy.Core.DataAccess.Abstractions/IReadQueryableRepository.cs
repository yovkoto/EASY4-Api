namespace Light.Easy.Core.DataAccess.Abstractions
{
    using System.Linq;

    public interface IReadQueryableRepository<TEntity, TKey> : IReadRepository<TEntity, TKey>
    {
        IQueryable<TEntity> Query();
    }
}
