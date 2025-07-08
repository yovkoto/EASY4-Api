namespace Light.Easy.Ds.BusinessLogic.Abstractions
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Ds.Domain.Dtos;
    using Light.Easy.Ds.Domain.Messages;
    using Light.Easy.Ds.Domain.Model;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit.Saga;

    public interface ISignerService
    {
        public Task<SignStartResponse> SendSignRequest(SignStartRequestMessage signStartRequest);

        Task<IEnumerable<Document>> Process(string idnowOrderId, string externalOrderId, string brandKey = "");

        Task<OrderDTO> Archive(ArchiveModel config);

        Task<Archive> PrepareArchive(string externalOrderId, DigitalSignArchiveDTO archive = null, bool isFetch = false);

        Task<IEnumerable<DocumentDTO>> TriggerDownload(Guid orderId, string idnowOrderId);

        Task<DigitalSignArchiveDTO> LoadArchive(Guid orderId);

        Task<DigitalSignArchiveDTO> LoadArchive(string remoteOrderId);

        Task<DigitalSignArchiveDTO> Verify(VerifyModel model);

        Task<DigitalSignArchiveDTO> CancelOrder(CleanupModel model);

        Task<DigitalSignArchiveDTO> DeleteIdent(CleanupModel model);

        Task<DsCallbackModel> Fetch(Guid id);

        Task CancelPrevious(Guid orderId);
    }
}
