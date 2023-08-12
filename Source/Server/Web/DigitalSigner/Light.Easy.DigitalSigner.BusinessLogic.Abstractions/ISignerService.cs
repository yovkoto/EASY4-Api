namespace Light.Easy.DigitalSigner.BusinessLogic.Abstractions
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.DigitalSigner.Domain.Dtos;
    using Light.Easy.DigitalSigner.Domain.Messages;
    using Light.Easy.Domain.Shared.Models;

    public interface ISignerService
    {
        public Task<SignStartResponse> SendSignRequest(SignStartRequestMessage signStartRequest);

        public Task<Document> DownloadSignedBase64Pdf(string orderId);

        public Task<IEnumerable<Document>> DownloadImagesBase64(string orderId);
    }
}
