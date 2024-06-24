namespace Light.Easy.Booking.Domain
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Models.Filter;

    public class DigitalSignArchiveDTO : ILinqFilterResponseModel, IHasKid
    {
        public int Id { get; set; }

        public Guid OrderId { get; set; }

        public string Creator { get; set; }

        public string ConfirmBy { get; set; }

        public DateTime? ConfirmDate { get; set; }

        public int StatusId { get; set; }

        public string RemoteOrderId { get; set; }

        public string Brand { get; set; }

        public string Msisdn { get; set; }

        public EBusinessCase BusinessCase { get; set; }

        public EActivationType ActivationType { get; set; }

        public DateTime CreateDate { get; set; }

        public DateTime? Downloaded { get; set; }

        public string SessionId { get; set; }

        public Guid? Kid { get; set; }

        [NotMapped]
        public EArchiveStatus Status { get { return (EArchiveStatus)this.StatusId; } set { this.StatusId = (int)value; } }
    }
}
