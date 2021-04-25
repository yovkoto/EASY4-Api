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
        public string Username { get; set; }

        public int Type { get; set; }

        public string Name { get; set; }

        public string ContentType { get; set; }

        public virtual Order Order { get; set; }

        [NotMapped]
        public EDocumentType DocumentType { get { return (EDocumentType)this.Type; } set { this.Type = (int)value; } }
    }
}
