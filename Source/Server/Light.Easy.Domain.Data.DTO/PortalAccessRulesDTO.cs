namespace Light.Easy.Domain.Data.DTO
{
    using System;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Services.Mapping;

    public class PortalAccessRulesDTO : BaseModelContext<int>, IContainsError
    {
        public DateTime? HourFrom { get; set; }

        public DateTime? HourTo { get; set; }

        public DateTime DateFrom { get; set; }

        public DateTime DateTo { get; set; }

        public EPortalActivationType Type { get; set; } = EPortalActivationType.Undefined;

        public string Void { get; set; }
    }
}
