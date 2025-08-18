namespace Light.Easy.Scim.Domain.DataAccess.Entities
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Web.Scim.DataAccess;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class AccountProperty : BaseEntityCreatedChanged<int>
    {
        private const string ScimAccountTableName = nameof(ScimDbContext.Account);

        // Id (int) comes from base class

        [Required]
        [ForeignKey(ScimAccountTableName)]
        public int AccountId { get; set; }

        [Required]
        [ForeignKey(nameof(Entities.Property))]
        public int PropertyId { get; set; }

        [Required]
        [ForeignKey(nameof(Version))]
        public int VersionId { get; set; }

        [Required]
        public string Value { get; set; }

        public virtual ScimAccount Account { get; set; }

        public virtual Property Property { get; set; }
        public virtual ScimDefinitionVersion Version { get; set; }
    }
}
