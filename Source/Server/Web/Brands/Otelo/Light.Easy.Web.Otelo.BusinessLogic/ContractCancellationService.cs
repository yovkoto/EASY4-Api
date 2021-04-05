namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using Light.Easy.Web.Otelo.BusinessLogic.Abstractions;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Light.Easy.Booking.Domain;

    public class ContractCancellationService : BaseService, IContractCancellationService
    {
        private readonly IContractCancellationRepository contractCancelationRepository;
        private readonly ICustomerService customerService;
        private readonly IBrandApiService brandApiService;

        public ContractCancellationService(
            IContractCancellationRepository repository,
            ICustomerService customerService,
            IBrandApiService brandApiService)
        {
            this.contractCancelationRepository = repository;
            this.customerService = customerService;
            this.brandApiService = brandApiService;
        }

        public async Task<bool> SetCancellation(OperationContext operation)
        {
            var customerContract = await this.customerService.GetCustomerContractAsync(operation);

            var contractCancellation = new ContractCancellation
            {
                contractId = customerContract.contractId,
            };

            return default;
        }

        public Task<object> GetCancellation(OperationContext operation)
            => default;
    }
}