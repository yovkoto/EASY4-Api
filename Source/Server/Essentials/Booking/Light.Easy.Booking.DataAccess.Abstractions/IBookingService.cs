namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Booking.Domain.Filter;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Models.DTO.Booking;
    using OfficeOpenXml;

    /// <summary>
    /// intrface to describe all booking processes
    /// </summary>
    public interface IBookingService : IContainerService
    {
        Task<ProcessDTO> Auto(ProcessDTO process);

        Task<ProcessDTO> Initiate(Guid orderId);

        Task<ProcessDTO> GetProcessForExistingCustomerAsync(Guid id);

        Task<OrderDocumentsDTO> AddDocumentsToOrderAsync(OperationContext context);

        Task<OrderDTO> AddDocumentToOrderAsync(IAddDocumentToOrder document);

        Task<ContractDTO> AddContractToOrderAsync(OrderDTO order, Action<Contract> apply);

        Task<ContractDTO> ConfirmContractAsync(ContractDTO order);

        Task<ContractDTO> ConfirmAddOptionAsync(int contractId, OptionDTO option);

        Task<OrderDTO> GetOrderAsync(Guid id);

        Task<OrderHistoryDTO> AddOrderHistoryAsync(OrderHistoryDTO orderHistory, string ktmToken = "");

        Task<ProcessDTO> GetProcessAsync(Guid id);

        Task<IEnumerable<DigitalSignArchive>> GetDigitalSignArchives();

        Task<OrderDTO> CreateOrUpdateOrderAsync(OrderDTO order);

        Task UpdateContract(UpdateContractRequestDTO contract);

        public IEnumerable<ActivationType> GetActivationTypes();

        public IEnumerable<BusinessCase> GetBysinessCaseTypes();

        public IEnumerable<PortationType> GetPortationTypes();

        Task<LinqFilterResponse> LinqFilter(ProcessFilterCriteria model);

        public Task<ArchiveResponse> Archive(ProcessDTO process);

        Task<DigitalSignArchiveResponse> FilterDsArchive(DigitalSignArchiveFilterCriteria model);

        Task UpdateDsArchiveDownloadedInfo(Guid orderId, DateTime downloadedOne);

        Task ImportOrderStateCable(List<ExcelRangeBase> records);

        Task<IEnumerable<OrderStateCable>> Get();

        Task<DigitalSignSkipReason> AddSkipReason(DigitalSignSkipReason skipReason);

        Task<DigitalSignSkipReason> AutoSkipReason(DigitalSignSkipReason skipReason);

        Task SetEposId(Guid orderId, string eposId);
    }
}
