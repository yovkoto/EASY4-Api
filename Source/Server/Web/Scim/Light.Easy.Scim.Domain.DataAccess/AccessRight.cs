namespace Light.Easy.Scim.Domain.DataAccess
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Light.Easy.Domain.Data.Base; // assuming you have a base entity class here

    public class AccessRight : BaseEntityCreatedChanged<int> // inherit base entity for common props
    {
        public AccessRight()
            : base()
        {
        }

        [Required]
        [MaxLength(255)]
        public string AcessRight_ID { get; set; }

        [Required]
        public string AccessRightName { get; set; }
    }
}
