namespace Light.Easy.Scim.Domain.DataAccess.Entities
{
    using Light.Easy.Domain.Data.Base;
    using System.ComponentModel.DataAnnotations;

    public class ScimDefinitionVersion : BaseEntityCreatedChanged<int>
    {
        // Id (int) comes from base class

        [Required]
        [MaxLength(255)]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }
    }
}
