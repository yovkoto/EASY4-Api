namespace Light.Easy.Core.Cache.DataAccess.Abstractions
{
    using System.Threading.Tasks;

    public interface IReadWriteRepository<TEntity> : IReadRepository<TEntity>, Domain.DataAccess.Abstractions.IReadWriteRepository<TEntity>
    {
        Task<TEntity> GetCachedAsync(string key);
    }
}
