namespace Light.Easy.Ds.BusinessLogic.Abstractions
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Ds.Domain.Dtos;
    using Light.Easy.Ds.Domain.Messages;
    using Light.Easy.Ds.Domain.Model;

    public interface ISignerService
    {
        public Task<SignStartResponse> SendSignRequest(SignStartRequestMessage signStartRequest);

        Task<IEnumerable<Document>> Process(string idnowOrderId, string externalOrderId, string brandKey = "");

        Task<object> Archive(string externalOrderId);

        Task<Archive> GetArchive(string externalOrderId);
    }
}
