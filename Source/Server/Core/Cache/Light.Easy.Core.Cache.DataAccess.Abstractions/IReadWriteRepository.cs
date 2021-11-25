namespace Light.Easy.Core.Cache.DataAccess.Abstractions
{
    public interface IReadWriteRepository<TEntity> : IReadRepository<TEntity>, Domain.DataAccess.Abstractions.IReadWriteRepository<TEntity>
    {

    }
}
