namespace Light.Easy.Scim.Domain.DataAccess.Entities
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Web.Scim.DataAccess;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Membership : BaseEntityCreatedChanged<int>
    {
        private const string ScimAccountTableName = nameof(ScimDbContext.Account);

        // Id (int) comes from base class

        [Required]
        [ForeignKey(ScimAccountTableName)]
        public int AccountId { get; set; }

        [Required]
        [ForeignKey(nameof(AccessRight))]
        public int AccessRightId { get; set; }

        [Required]
        [MaxLength(255)]
        public string M_U_ID { get; set; } // Foreign key to AccountTable (varchar(255))

        [Required]
        [MaxLength(255)]
        public string M_AR_ID { get; set; } // Foreign key to AccessRight (varchar(255))

        public virtual ScimAccount Account { get; set; }

        public virtual AccessRight AccessRight { get; set; }
    }
}