namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("ContractCancellation", Schema = EntityBase.DefaultSchema)]
    public class ContractCancellation : BaseEntity<int>
    {
        public int contractId { get; set; }

        public string remoteContractId { get; set; }

        public string model { get; set; }

        public virtual Contract contract { get; set; }
    }
}