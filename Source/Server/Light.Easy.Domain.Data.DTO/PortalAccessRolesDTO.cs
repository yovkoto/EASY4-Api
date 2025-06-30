namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using System;

    public class PortalAccessRolesDTO : BaseModelContext<int>, IContainsError
    {
        public int PortalAccessRuleId { get; set; }

        public Guid RoleId { get; set; }
    }
}
