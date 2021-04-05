namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("ContractCancellation", Schema = EntityBase.DefaultSchema)]
    public class ContractCancellation : BaseEntity<string>
    {
        public string contractId { get; set; }

        public string cancellationValue { get; set; }

        public virtual Contract contract { get; set; }
    }
}