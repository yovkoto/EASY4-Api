namespace Light.Easy.Domain.Data.DTO
{
    using System.Collections.Generic;

    public class CustomerContractCancellationDTO
    {
        public int CustomerId { get; set; }

        public string RemoteCustomerId { get; set; }

        public List<ContractDTO> Contracts { get; set; }
    }
}