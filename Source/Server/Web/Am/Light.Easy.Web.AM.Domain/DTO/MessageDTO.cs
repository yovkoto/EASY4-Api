namespace Light.Easy.Web.AM.Domain.DTO
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Web.AM.Domain.Enums;

    public class MessageDTO : BaseEntityCreated<Guid>
    {
        public string CreatedBy { get; set; }

        public int GroupId { get; set; }

        public DateTime ValidFrom { get; set; }

        public DateTime ValidTo { get; set; }

        public string Text { get; set; }

        public EMessageType TypeId { get; set; }

        public EMessageContentType ContentTypeId { get; set; }
    }
}
