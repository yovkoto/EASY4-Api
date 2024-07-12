namespace Light.Easy.Web.AM.Domain.DTO
{
    using System;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Web.AM.Domain.Enums;

    public class GroupDTO : BaseEntity<Guid>
    {
        public string Name { get; set; }

        public Guid ApplicationId { get; set; }

        public EGroupType TypeId { get; set; }
    }
}
