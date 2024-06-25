namespace Light.Easy.Booking.Domain
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;

    public class DigitalSignArchive : IHasCreator
    {
        [Key]
        public int Id { get; set; }

        public Guid OrderId { get; set; }

        [ForeignKey(nameof(OrderId))]
        public virtual Order Order { get; set; }

        public string Creator { get; set; }

        public string ConfirmBy { get; set; }

        public DateTime? ConfirmDate { get; set; }

        public int? Status { get; set; }

        public string RemoteOrderId { get; set; }

        public string Brand { get; set; }

        public string Msisdn { get; set; }

        public EBusinessCase BusinessCase { get; set; }

        public EActivationType ActivationType { get; set; }

        public DateTime CreateDate { get; set; }

        public string SessionId { get; set; }

        public DateTime? Downloaded { get; set; }

        public Guid? KId { get; set; }
    }
}
