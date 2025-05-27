namespace Light.Easy.Booking.Domain
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Shared.Attributes;
    using Newtonsoft.Json;

    public class Document : BaseEntityCreated<Guid>, IAccessVoid, IHasJsonStrings
    {
        public string Username { get; set; }

        public int Type { get; set; }

        public string Name { get; set; }

        public string ContentType { get; set; }

        public string Location { get; set; }

        public string IdNowRemoteOrderId { get; set; }

        [NotMapped]
        [Easy.Domain.Common.Interfaces.JsonObject(Target = nameof(Location))]
        public DocumentLocation LocationObject { get; set; }

        [Parent]
        public virtual Order Order { get; set; }

        public EDocumentType DocumentType
        {
            get { return (EDocumentType)this.Type; }
            set { this.Type = (int)value; }
        }

        public void Prepare()
        {

        }
    }

    public class DocumentLocation
    {
        public EDocumentLocationType Type { get; set; }

        public string Path { get; set; }

        public string Link { get; set; }

        public override string ToString() => JsonConvert.SerializeObject(this);
    }

    public enum EDocumentLocationType
    {
        Undefined = 0,
        Url = 1,
        Azure = 2
    }
}
