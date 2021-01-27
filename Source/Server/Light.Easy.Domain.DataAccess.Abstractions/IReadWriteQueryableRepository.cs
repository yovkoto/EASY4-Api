namespace Light.Easy.Domain.DataAccess.Abstractions
{
    public interface IReadWriteQueryableRepository<TEntity, TKey> : IReadWriteRepository<TEntity, TKey>
    {
        //void RemoveRange(IEnumerable<TEntity> entities);
    }
}
