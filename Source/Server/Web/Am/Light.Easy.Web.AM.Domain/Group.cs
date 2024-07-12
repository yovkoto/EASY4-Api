namespace Light.Easy.Web.AM.Domain
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Domain.Enums;

    public class Group : BaseEntity<Guid>
    {
        public string Name { get; set; }

        [ForeignKey(nameof(ApplicationType))]
        public Guid ApplicationId { get; set; }

        public ApplicationType ApplicationType { get; set; }

        public EGroupType TypeId { get; set; }
    }
}
