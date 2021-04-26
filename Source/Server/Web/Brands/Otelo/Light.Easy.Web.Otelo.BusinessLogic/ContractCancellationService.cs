namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using Light.Easy.Web.Otelo.BusinessLogic.Abstractions;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.Abstractions;
    using MassTransit;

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

    }
}