namespace Light.Easy.Scim.Domain.DataAccess.Entities
{
    using Light.Easy.Domain.Data.Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ScimAccount : BaseEntityCreatedChanged<int>
    {
        [Required]
        [MaxLength(255)]
        public string UniqueId { get; set; }

        [Required]
        [MaxLength(255)]
        public string ExternalId { get; set; }
 
        public virtual ICollection<Membership> Memberships { get; set; }

        public virtual ICollection<AccountProperty> Properties { get; set; }
        public virtual ICollection<ViewSPROCTest> TEST { get; set; }
    }
}
