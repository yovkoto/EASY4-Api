using Light.Easy.DigitalSigner.Domain.Dtos;
using Light.Easy.DigitalSigner.Domain.Messages;
using System.Threading.Tasks;

namespace Light.Easy.DigitalSigner.BusinessLogic.Abstractions
{
    public interface ISignerService
    {
        public Task<SignStartResponse> SendSignRequest(SignStartRequestMessage signStartRequest);
        public Task<string> DownloadSignedBase64Pdf(string orderId);
    }
}
