namespace Light.Easy.EPM.DataAccess.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;

    public interface IOptionService : IReadWriteService<Option, int>
    {
        //        Task<IQueryable<Option>> All();
    }
}
