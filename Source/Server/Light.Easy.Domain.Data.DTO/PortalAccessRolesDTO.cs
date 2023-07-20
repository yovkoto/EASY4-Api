namespace Light.Easy.Domain.Data.DTO
{
    using System;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Services.Mapping;

    public class PortalAccessRolesDTO: BaseModelContext<int>, IContainsError
    {
        public int PortalAccessRuleId { get; set; }

        public Guid RoleId { get; set; }

    }
}
