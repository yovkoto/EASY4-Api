using Light.Easy.Core.Abstractions;
using Light.Easy.Store.Domain;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Light.Easy.Store.DataAccess.Abstractions
{
    public interface IOptionService : IReadService<Option, int>
    {
//        Task<IQueryable<Option>> All();
    }
}
