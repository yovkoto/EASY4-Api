namespace Light.Easy.Booking.Domain
{
    using System;
    using Light.Easy.Domain.Common.Enums;

    public class DigitalSignArchiveDTO
    {
        public int Id { get; set; }

        public Guid OrderId { get; set; }

        public string Creator { get; set; }

        public string ConfirmBy { get; set; }

        public DateTime? ConfirmDate { get; set; }

        public int Status { get; set; }

        public string RemoteOrderId { get; set; }

        public string Brand { get; set; }

        public string Msisdn { get; set; }

        public EBusinessCase BusinessCase { get; set; }

        public EActivationType ActivationType { get; set; }

        public DateTime CreateDate { get; set; }

        public Guid? SessionId { get; set; }

        public Guid? KId { get; set; }
    }
}
