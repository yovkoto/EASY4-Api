namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("ContractCancellation", Schema = EntityBase.DefaultSchema)]
    public class ContractCancellation : BaseEntity<int>
    {
        public int ContractId { get; set; }

        public string RemoteContractId { get; set; }

        public string Model { get; set; }

        public virtual Contract Contract { get; set; }
    }
}