namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Data.Base;

    public class DigitalSignSkipReason : EntityCreated
    {
        public int Id { get; set; }

        public string SelectedReason { get; set; }

        public string Username { get; set; }

        public string ContractId { get; set; }

        public string Msisdn { get; set; }

        public string Brand { get; set; }
    }
}
