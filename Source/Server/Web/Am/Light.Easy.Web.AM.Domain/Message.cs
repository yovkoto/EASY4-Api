namespace Light.Easy.Web.AM.Domain
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Web.AM.Domain.Enums;
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Message : BaseEntityCreated<Guid>
    {
        public string CreatedBy { get; set; }

        [ForeignKey(nameof(Group))]
        public Guid GroupId { get; set; }

        public Group Group { get; set; }

        public DateTime ValidFrom { get; set; }

        public DateTime ValidTo { get; set; }

        public string Text { get; set; }

        public EMessageType TypeId { get; set; }
    }
}
