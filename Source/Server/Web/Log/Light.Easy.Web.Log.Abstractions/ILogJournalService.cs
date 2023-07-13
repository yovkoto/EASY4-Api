namespace Light.Easy.Web.Log.Abstractions
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.Log.Domain;
    using Light.Easy.Web.Log.Domain.Filter;

    public interface ILogJournalService : IReadWriteRepository<LogJournal>
    {
        Task<LinqFilterResponse> LinqFilter(JournalFilterCriteria model);

        Task<IEnumerable<int>> GetJournalTypes();
    }
}
