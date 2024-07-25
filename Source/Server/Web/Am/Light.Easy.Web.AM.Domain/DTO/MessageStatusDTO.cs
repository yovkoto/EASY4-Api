namespace Light.Easy.Web.AM.Domain.DTO
{
    using System;
    using Light.Easy.Web.AM.Domain.Enums;

    public class MessageStatusDTO
    {
        public Guid MessageId { get; set; }

        public string EmployeeId { get; set; }

        public EMessageStatusType TypeId { get; set; }
    }
}
