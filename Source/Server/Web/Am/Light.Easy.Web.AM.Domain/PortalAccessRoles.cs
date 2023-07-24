namespace Light.Easy.Web.AM.Domain
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Web.Am.Domain;
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    public class PortalAccessRoles : BaseEntity<int>
    {
        public int PortalAccessRuleId { get; set; }

        [ForeignKey(nameof(PortalAccessRuleId))]

        public virtual PortalAccessRules PortalAccessRule { get; set; }

        public Guid RoleId { get; set; }

        [ForeignKey(nameof(RoleId))]

        public virtual Role Role { get; set; }
    }
}
