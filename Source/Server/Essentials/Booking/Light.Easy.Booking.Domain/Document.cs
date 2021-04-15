namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Document", Schema = EntityBase.DefaultSchema)]
    public class Document : BaseEntityCreated<Guid>, IAccessVoid
    {
        public string username { get; set; }

        public int type { get; set; }

        public string name { get; set; }

        public string contentType { get; set; }

        public virtual Order order { get; set; }

        [NotMapped]
        public EDocumentType documentType { get { return (EDocumentType)this.type; } set { this.type = (int)value; } }
    }
}
