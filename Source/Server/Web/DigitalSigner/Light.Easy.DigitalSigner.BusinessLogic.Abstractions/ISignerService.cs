namespace Light.Easy.DigitalSigner.BusinessLogic.Abstractions
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.DigitalSigner.Domain.Dtos;
    using Light.Easy.DigitalSigner.Domain.Messages;
    using Light.Easy.DigitalSigner.Domain.Model;
    using Light.Easy.Domain.Shared.Models;

    public interface ISignerService
    {
        public Task<SignStartResponse> SendSignRequest(SignStartRequestMessage signStartRequest);

        Task<IEnumerable<Document>> Process(string idnowOrderId, string externalOrderId);

        Task<object> Archive(string externalOrderId);

        Task<Archive> GetArchive(string externalOrderId);
    }
}
