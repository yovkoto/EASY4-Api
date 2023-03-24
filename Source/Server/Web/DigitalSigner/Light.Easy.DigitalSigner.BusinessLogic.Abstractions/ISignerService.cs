using Light.Easy.DigitalSigner.Domain.Dtos;
using System.Threading.Tasks;

namespace Light.Easy.DigitalSigner.BusinessLogic.Abstractions
{
    public interface ISignerService
    {
        public Task<SignStartResponse> SendSignRequest(SignStartRequest signStartRequest);
        public Task<string> DownloadSignedBase64Pdf(string orderId);
    }
}
