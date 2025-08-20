namespace Light.Easy.Scim.Domain.DataAccess.Entities
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Scim.Domain.DataAccess.DBObjects;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class AccountProperty : BaseEntityCreatedChanged<int>
    {
        // Id (int) comes from base class
        [Required]
        [ForeignKey(Tables.Account)]
        public int AccountId { get; set; }

        [Required]
        [ForeignKey(Tables.Property)]
        public int PropertyId { get; set; }

        [Required]
        [ForeignKey(Tables.Version)]
        public int VersionId { get; set; }

        [Required]
        public string Value { get; set; }

        public virtual ScimAccount Account { get; set; }

        public virtual Property Property { get; set; }
        public virtual ScimDefinitionVersion Version { get; set; }
    }
}
