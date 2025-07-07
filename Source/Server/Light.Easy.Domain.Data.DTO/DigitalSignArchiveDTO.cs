namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Models.Filter;
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    public class DigitalSignArchiveDTO : ILinqFilterResponseModel, IHasKid
    {
        public int Id { get; set; }

        public Guid OrderId { get; set; }

        public string Creator { get; set; }

        public string ConfirmBy { get; set; }

        public DateTime? ConfirmDate { get; set; }

        public DateTime? CallbackDate { get; set; }

        public DateTime? TriggeredDownloadDate { get; set; }

        public int StatusId { get; set; }

        public string RemoteOrderId { get; set; }

        public string Brand { get; set; }

        public string Msisdn { get; set; }

        // 20-25-04-16 sm: raw response of idnow getident.
        public string Ident { get; set; }

        public EBusinessCase BusinessCase { get; set; }

        public EActivationType ActivationType { get; set; }

        public DateTime CreateDate { get; set; }

        public DateTime? Downloaded { get; set; }

        public string SessionId { get; set; }

        public bool? IsActive { get; set; }

        public Guid? Kid { get; set; }

        public DateTime? ReceiveUi { get; set; }

        public DateTime? ReceiveApi { get; set; }

        public DateTime? CancelDate { get; set; }

        public DateTime? DeleteDate { get; set; }

        [NotMapped]
        public EArchiveStatus Status { get { return (EArchiveStatus)this.StatusId; } set { this.StatusId = (int)value; } }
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
