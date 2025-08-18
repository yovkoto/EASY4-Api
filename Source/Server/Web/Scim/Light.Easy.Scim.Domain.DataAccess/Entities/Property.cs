namespace Light.Easy.Scim.Domain.DataAccess.Entities
{
    using Light.Easy.Domain.Data.Base;
    using System.ComponentModel.DataAnnotations;

    public class Property : BaseEntityCreatedChanged<int>
    {
        // Id (int) comes from base class

        [Required]
        public string Name { get; set; }
    }
}
