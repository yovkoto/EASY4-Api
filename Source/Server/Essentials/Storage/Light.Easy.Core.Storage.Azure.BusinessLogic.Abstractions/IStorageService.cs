using System.IO;
using System.Threading.Tasks;

namespace Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions
{
    public interface IStorageService
    {
        Task<bool> Save(string id, Stream stream, string contentType = "image/jpeg");
    }
}
