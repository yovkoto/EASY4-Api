namespace Light.Easy.Web.AM.Domain.DTO
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Web.AM.Domain.Enums;
    using System;

    public class GroupDTO : BaseEntity<int>
    {
        public string Name { get; set; }

        public Guid ApplicationId { get; set; }

        public EGroupType TypeId { get; set; }
    }
}
