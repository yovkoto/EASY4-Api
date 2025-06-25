using System.ComponentModel.DataAnnotations;
using Light.Easy.Domain.Data.Base; // assuming you have a base entity class here

namespace Light.Easy.Scim.Domain.DataAccess.Entities
{
    public class AccessRight : BaseEntityCreatedChanged<int> // inherit base entity for common props
    {
        public AccessRight()
            : base()
        {
        }

        [Required]
        [MaxLength(255)]
        public string AR_ID { get; set; }

        [Required]
        [MaxLength(255)]
        public string AccessRightName { get; set; }
    }
}
