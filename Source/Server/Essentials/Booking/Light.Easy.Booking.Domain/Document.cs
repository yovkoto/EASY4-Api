namespace Light.Easy.Booking.Domain
{
    using System;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Shared.Attributes;

    public class Document : BaseEntityCreated<Guid>, IAccessVoid
    {
        public string Username { get; set; }

        public int Type { get; set; }

        public string Name { get; set; }

        public string ContentType { get; set; }

        [Parent]
        public virtual Order Order { get; set; }

        public EDocumentType DocumentType
        {
            get { return (EDocumentType)this.Type; }
            set { this.Type = (int)value; }
        }
    }
}
