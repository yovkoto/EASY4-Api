namespace Light.Easy.Web.Otelo.BusinessLogic.Abstractions
{
    using Light.Easy.Booking.Domain;
    public interface IContractCancellationService
    {
        void AddCancellation(ContractCancellation cancellation);

    }
}
