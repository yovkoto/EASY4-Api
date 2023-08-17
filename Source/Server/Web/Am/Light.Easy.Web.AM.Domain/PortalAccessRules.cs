namespace Light.Easy.Web.AM.Domain
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Web.AM.Domain.Enums;

    public class PortalAccessRules : BaseEntityChanged<int>
    {
        public DateTime? HourFrom { get; set; }

        public DateTime? HourTo { get; set; }

        public DateTime DateFrom { get; set; }

        public DateTime DateTo { get; set; }

        public AccessTypeEnum Type { get; set; } = AccessTypeEnum.Undefined;

        public string Void { get; set; }

        [NotMapped]
        public EDay DaysOfWeek { get; set; }
    }
}
