using Light.Easy.Domain.Data.Base;
using System.ComponentModel.DataAnnotations;

namespace Light.Easy.Scim.Domain.DataAccess.Entities
{
    public class Membership : BaseEntityCreatedChanged<int>
    {
        // Id (int) comes from base class

        [Required]
        [MaxLength(255)]
        public string M_U_ID { get; set; } // Foreign key to AccountTable (varchar(255))

        [Required]
        [MaxLength(255)]
        public string M_AR_ID { get; set; } // Foreign key to AccessRight (varchar(255))


        // Optional navigation properties:
        // public AccountTable AccountTable { get; set; }
        // public AccessRight AccessRight { get; set; }
    }
}