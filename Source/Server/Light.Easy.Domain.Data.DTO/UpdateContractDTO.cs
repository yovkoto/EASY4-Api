namespace Light.Easy.Domain.Data.DTO
{
    using System;

    public class UpdateContractRequestDTO : UpdateContractDTO
    {
        public int Id { get; set; }

        public string CustomerId { get; set; }
    }

    public class UpdateContractDTO
    {
        public string ContractId { get; set; }

        public string Msisdn { get; set; }

        public DateTime BookingDate { get; set; }
    }
}
