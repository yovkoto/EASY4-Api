using System.IO;
using System.Threading.Tasks;

namespace Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions
{
    public interface IStorageService
    {
        Task<bool> Save(Stream stream);
    }
}
