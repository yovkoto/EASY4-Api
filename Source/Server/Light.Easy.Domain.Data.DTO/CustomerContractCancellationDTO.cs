namespace Light.Easy.Domain.Data.DTO
{
    public class CustomerContractCancellationDTO
    {
        public string contractId { get; set; }

        public string customerId { get; set; }

        public ContractDTO contract { get; set; }
    }
}