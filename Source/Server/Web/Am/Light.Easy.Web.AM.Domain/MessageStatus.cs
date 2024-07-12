namespace Light.Easy.Web.AM.Domain
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;
    using Light.Easy.Web.AM.Domain.Enums;

    public class MessageStatus
    {
        [ForeignKey(nameof(Message))]
        public Guid MessageId { get; set; }

        public Message Message { get; set; }

        public string EmployeeId { get; set; }

        public EMessageStatusType TypeId { get; set; }
    }
}
