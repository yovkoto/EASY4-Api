namespace Light.Easy.Epos.BusinessLogic.Abstractions
{
    using System;
    using System.IO;
    using System.Threading.Tasks;

    public interface IEposClientService
    {
        Task<bool> MakeRequest(Stream xmlStream, string fileName, Action<Stream> callback);
    }
}
