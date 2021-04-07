namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using Light.Easy.Web.Otelo.BusinessLogic.Abstractions;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Web.Otelo.Domain.Request;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Light.Easy.Web.Otelo.Domain.Response;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Newtonsoft.Json;
    using Light.Easy.Domain.Services.Mapping;
    using Contract = Booking.Domain.Contract;

    public class ContractCancellationService : BaseService, IContractCancellationService
    {
        private readonly IContractCancellationRepository contractCancelationRepository;
        private readonly ICustomerService customerService;
        private readonly IBrandApiService brandApiService;
        private readonly AuthTokenRepository tokenRepository;

        public ContractCancellationService(
            IContractCancellationRepository contractCancellationRepository,
            ICustomerService customerService,
            IBrandApiService brandApiService,
            AuthTokenRepository tokenRepository)
        {
            this.contractCancelationRepository = contractCancellationRepository;
            this.customerService = customerService;
            this.brandApiService = brandApiService;
            this.tokenRepository = tokenRepository;
        }

        public async Task<bool> SetTerminationCancellation(OperationContext operation)
        {
            var customerContract = await this.customerService.GetCustomerContractAsync(operation);

            var token = await this.tokenRepository.Get(operation);

            var cancellationValue = this.brandApiService
                .Run<CustomerContractTerminationCancellationResponse, CustomerContractTerminationCancellation>(
                    base.PrepareRequest(new CustomerContracTerminationCancellationRequest(operation, customerContract.customerId), token));

            if (cancellationValue.data.terminationReasons.Length == 0)
            {
                return false;
            }

            var contractCancellation = new ContractCancellation
            {
                contractId = customerContract.contractId,
                cancellationValue = JsonConvert.SerializeObject(cancellationValue.data),
                contract = MappingExtensions.To<Contract>(customerContract.contract)
            };

            return true;
        }

        public async Task<bool> SetDismissalCancellation(OperationContext operation)
        {
            var customerContract = await this.customerService.GetCustomerContractAsync(operation);

            var token = await this.tokenRepository.Get(operation);

            var cancellationValue = this.brandApiService
                .Run<CustomerContractDismissalCancellationResponse, CustomerContractDismissalCancellation>(
                    base.PrepareRequest(new CustomerContracDismissalCancellationRequest(operation, customerContract.customerId), token));

            if (cancellationValue.data.possibleDismissal.possibleDismissalReasons.Length == 0)
            {
                return false;
            }

            // var contract = await this.contractCancelationRepository.GethContract(customerContract.customerId, customerContract.contractId);

            var contractCancellation = new ContractCancellation
            {
                contractId = customerContract.contractId,
                cancellationValue = JsonConvert.SerializeObject(cancellationValue.data),
                contract = MappingExtensions.To<Contract>(customerContract.contract)
            };

            this.contractCancelationRepository.Add(contractCancellation);

            return true;
        }

        public Task<object> GetCancellation(OperationContext operation)
            => default;
    }
}