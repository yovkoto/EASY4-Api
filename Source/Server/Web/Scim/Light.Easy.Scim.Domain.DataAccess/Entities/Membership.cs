using Light.Easy.Domain.Data.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Light.Easy.Scim.Domain.DataAccess.Entities
{
    public class Membership : BaseEntityCreatedChanged<int>
    {
        private const string ScimAccountTableName = "Account";

        // Id (int) comes from base class

        [Required]
        [ForeignKey(ScimAccountTableName)]
        public int AccountId { get; set; }

        [Required]
        [ForeignKey(nameof(AccessRight))]
        public int AccessRightId { get; set; }

        [Required]
        [ForeignKey(ScimAccountTableName)]
        [MaxLength(255)]
        public string M_U_ID { get; set; } // Foreign key to AccountTable (varchar(255))

        [Required]
        [ForeignKey(nameof(AccessRight))]
        [MaxLength(255)]
        public string M_AR_ID { get; set; } // Foreign key to AccessRight (varchar(255))


        // Optional navigation properties:
        // public AccountTable AccountTable { get; set; }
        // public AccessRight AccessRight { get; set; }
    }
}