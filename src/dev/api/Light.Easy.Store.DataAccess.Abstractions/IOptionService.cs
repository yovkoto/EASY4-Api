namespace Light.Easy.Store.DataAccess.Abstractions
{
    using Light.Easy.Core.Abstractions;
    using Light.Easy.Store.Domain;

    public interface IOptionService : IReadService<Option, int>
    {
        //        Task<IQueryable<Option>> All();
    }
}
