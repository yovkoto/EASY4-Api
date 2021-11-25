using Light.Easy.Domain.Abstractions;

namespace Light.Easy.Core.Cache.DataAccess.Abstractions
{
    public interface IReadRepository<TEntity> : Domain.DataAccess.Abstractions.IReadRepository<TEntity>
    {
        object Serialize(TEntity obj);

        TEntity Deserialize(object serialized);
    }
}
