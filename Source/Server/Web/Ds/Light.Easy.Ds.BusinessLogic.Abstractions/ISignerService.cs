namespace Light.Easy.Ds.BusinessLogic.Abstractions
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Ds.Domain.Dtos;
    using Light.Easy.Ds.Domain.Messages;
    using Light.Easy.Ds.Domain.Model;
    using Light.Easy.Models.DTO.Booking;

    public interface ISignerService
    {
        public Task<SignStartResponse> SendSignRequest(SignStartRequestMessage signStartRequest);

        Task<IEnumerable<Document>> Process(string idnowOrderId, string externalOrderId, string brandKey = "");

        Task<IApiResponse<OrderDTO>> Archive(string externalOrderId);

        Task<Archive> PrepareArchive(string externalOrderId);
    }
}
