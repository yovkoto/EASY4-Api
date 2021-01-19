namespace Light.Easy.Store.DataAccess.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;

    public interface IOptionService : IReadService<Option, int>
    {
        //        Task<IQueryable<Option>> All();
    }
}
