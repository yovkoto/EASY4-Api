namespace Light.Easy.Web.IO.Domain.Models
{
    using Light.Easy.Domain.Data.Base;

    public class EmailBlackList : BaseEntityCreated<int>
    {
        public string Email { get; set; }

        public string Reason { get; set; }

        public bool IsActive { get; set; }

        public string FileName { get; set; }
    }
}
