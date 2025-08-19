namespace Light.Easy.Scim.Domain.DataAccess.Entities
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Web.Scim.DataAccess;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class ViewSPROCTest : BaseEntity<int> // inherit base entity for common props
    {
        private const string ScimAccountTableName = nameof(ScimDbContext.Account);

        // Id (int) comes from base class

        [Required]
        [ForeignKey(ScimAccountTableName)]
        public int AccountId { get; set; }

        [Required]
        [MaxLength(255)]
        public string UniqueId { get; set; }

        [Required]
        [MaxLength(255)]
        public string ExternalId { get; set; }

        [Required]
        public string PropertyName { get; set; }

        [Required]
        public string Value { get; set; }

        [Required]
        [ForeignKey(nameof(Version))]
        public int VersionId { get; set; }

        public virtual ScimAccount Account { get; set; }

        public virtual Property Property { get; set; }
        public virtual ScimDefinitionVersion Version { get; set; }
    }
}
