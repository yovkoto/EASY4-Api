namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using System;

    public class UserSubstitutionDTO : BaseModelContext<Guid>, IContainsError
    {
        public DateTime From { get; set; }

        public DateTime? To { get; set; }

        public Guid SourceId { get; set; }

        public Guid TargetId { get; set; }

        public virtual UserDTO Source { get; set; }

        public virtual UserDTO Target { get; set; }
    }
}
