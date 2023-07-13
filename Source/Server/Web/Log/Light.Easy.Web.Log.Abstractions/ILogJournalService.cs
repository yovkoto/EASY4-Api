namespace Light.Easy.Web.Log.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.Log.Domain;
    using Light.Easy.Web.Log.Domain.Filter;
<<<<<<< HEAD
    using System.Collections.Generic;
    using System.Threading.Tasks;
=======
>>>>>>> ec1d12da262ac914567e276d1a3fdecc1a4217be

    public interface ILogJournalService : IReadWriteRepository<LogJournal>
    {
        Task<LinqFilterResponse> LinqFilter(JournalFilterCriteria model);

        Task<IEnumerable<int>> GetJournalTypes();
    }
}
