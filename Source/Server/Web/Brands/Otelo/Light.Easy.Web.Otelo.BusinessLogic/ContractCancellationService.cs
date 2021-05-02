namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using Light.Easy.Web.Otelo.BusinessLogic.Abstractions;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.Abstractions;
    using MassTransit;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Response;
    using Light.Easy.Web.Otelo.Domain.Request;
    using System.Threading.Tasks;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;

    public class ContractCancellationService : BaseService, IContractCancellationService
    {
        private readonly IContractCancellationRepository contractCancelationRepository;

        public ContractCancellationService(
            IBrandApiService brandApiService,
            ICache cache,
            IBookingService bookingService,
            IContractCancellationRepository contractCancellationRepository,
            IBus bus) : base(brandApiService, bookingService, cache, bus)
        {
            this.contractCancelationRepository = contractCancellationRepository;
        }

        public void AddCancellation(ContractCancellation cancellation)
            => this.contractCancelationRepository.Add(cancellation);

        public async Task<CustomerContractTerminationCancellation> GetContractTermination(OperationContext operation, AuthToken token)
        {
            var api = await base.brandApiService
                .RunAsync<CustomerContractTerminationCancellationResponse, CustomerContractTerminationCancellation>(
                    base.PrepareRequest(new CustomerContractTerminationCancellationRequest(operation, operation.ClientContext.ClientId), token));

            return api.Data;
        }

        public async Task<CustomerContractDismissalCancellation> GetContractDismissal(OperationContext operation, AuthToken token)
        {
            var api = await base.brandApiService
                .RunAsync<CustomerContractDismissalCancellationResponse, CustomerContractDismissalCancellation>(
                    base.PrepareRequest(new CustomerContractDismissalCancellationRequest(operation, operation.ClientContext.ClientId), token));

            return api.Data;
        }

        public ContractDismissalDTO DismissContract(OperationContext operation,
            AuthToken token)
        {
            var api = this.brandApiService
                .Run<ContractDismissalResponse, ContractDismissalDTO>(
                    this.PrepareRequest(new ContractDismissalRequest(operation), token));

            return api.Data;
        }

        public ContractTerminateDTO TerminateContract(OperationContext operation,
            AuthToken token)
        {
            var api = this.brandApiService
                .Run<ContractTerminateResponse, ContractTerminateDTO>(
                    this.PrepareRequest(new ContractTerminateRequest(operation), token));

            return api.Data;
        }

        //public async Task<bool> SetTerminationCancellation(OperationContext operation, AuthToken token)
        //{
        //    var customerContract = await this.GetCustomerContractsAsync(operation);

        //    foreach (var contract in customerContract.Contracts)
        //    {
        //        var cancellationValue = base.brandApiService
        //            .Run<CustomerContractTerminationCancellationResponse, CustomerContractTerminationCancellation>(
        //                base.PrepareRequest(new CustomerContractTerminationCancellationRequest(operation, contract.Msisdn), token));

        //        if (cancellationValue.Data is null || cancellationValue.Data.TerminationReasons is null || cancellationValue.Data.TerminationReasons.Length == 0)
        //        {
        //            return false;
        //        }

        //        var contractCancellation = new ContractCancellation
        //        {
        //            RemoteContractId = contract.ContractId,
        //            Model = JsonConvert.SerializeObject(cancellationValue.Data),
        //            ContractId = contract.Id
        //        };

        //        this.contractCancellationService.AddCancellation(contractCancellation);
        //    }

        //    return true;
        //}

        //public async Task<bool> SetDismissalCancellation(OperationContext operation, AuthToken token)
        //{
        //    var customerContract = await this.GetCustomerContractsAsync(operation);

        //    foreach (var contract in customerContract.Contracts)
        //    {
        //        var cancellationValue = this.brandApiService
        //            .Run<CustomerContractDismissalCancellationResponse, CustomerContractDismissalCancellation>(
        //                base.PrepareRequest(new CustomerContractDismissalCancellationRequest(operation, contract.Msisdn), token));

        //        if (cancellationValue.Data is null || cancellationValue?.Data?.PossibleDismissal?.PossibleDismissalReasons?.Length == 0)
        //        {
        //            return false;
        //        }

        //        var contractCancellation = new ContractCancellation
        //        {
        //            RemoteContractId = contract.ContractId,
        //            Model = JsonConvert.SerializeObject(cancellationValue.Data),
        //            ContractId = contract.Id
        //        };

        //        this.contractCancellationService.AddCancellation(contractCancellation);
        //    }

        //    return true;
        //}

    }
}