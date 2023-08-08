namespace Light.Easy.DigitalSigner.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.DigitalSigner.Domain.Dtos;
    using Light.Easy.DigitalSigner.Domain.Messages;

    public interface ISignerService
    {
        public Task<SignStartResponse> SendSignRequest(SignStartRequestMessage signStartRequest);

        public Task<string> DownloadSignedBase64Pdf(string orderId);
    }
}
