namespace Light.Easy.Web.AM.Domain.Models
{
    using System.ComponentModel.DataAnnotations;

    public class AccountHierarchy
    {
        [Required]
        public string Id { get; set; }

        public string? ParentId { get; set; }

        [Required]
        public int Level { get; set; }
    }
}
