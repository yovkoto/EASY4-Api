namespace Light.Easy.Web.EPM.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;

    public class Blacklist : BaseEntity<int>
    {
        public string BrandId { get; set; }

        public EMerchandiseType TypeId { get; set; }

        public string Key { get; set; }
    }
}
