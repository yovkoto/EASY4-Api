namespace Light.Easy.Web.Am.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    public class UserSubstitution : BaseEntity<Guid>
    {
        public DateTime From { get; set; }

        public DateTime? To { get; set; }

        [InverseProperty("UserSubstitutionSources")]
        public virtual User Source { get; set; }

        public Guid SourceId { get; set; }

        [InverseProperty("UserSubstitutionTargets")]
        public virtual User Target { get; set; }

        public Guid TargetId { get; set; }
    }
}
