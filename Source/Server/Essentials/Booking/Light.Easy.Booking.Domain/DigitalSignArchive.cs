namespace Light.Easy.Booking.Domain
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;

    public class DigitalSignArchive : DigitalSignArchiveDTO, IHasCreator
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(OrderId))]
        public virtual Order Order { get; set; }
    }

    public enum EArchiveStatus
    {
        Undefined = 0,
        Created = 1,
        Downloaded = 2,
        ManualConfirm = 4,
        Confirmed = 8
    }
}
