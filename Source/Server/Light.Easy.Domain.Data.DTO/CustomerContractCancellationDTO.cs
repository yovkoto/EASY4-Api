namespace Light.Easy.Domain.Data.DTO
{
    using System.Collections.Generic;

    public class CustomerContractCancellationDTO
    {
        public int customerId { get; set; }

        public string remoteCustomerId { get; set; }

        public List<ContractDTO> contracts { get; set; }
    }
}