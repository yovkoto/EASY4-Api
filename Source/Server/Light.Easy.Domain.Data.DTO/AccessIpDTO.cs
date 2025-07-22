namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using System;

    public class AccessIpDTO : BaseModelContext<int>, IContainsError
    {
        public string Ip { get; set; }

        public Guid UserId { get; set; }

        public int AccountId { get; set; }

        public Guid ApplicationId { get; set; }
    }
}
