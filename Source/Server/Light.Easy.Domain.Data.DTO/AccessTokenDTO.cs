namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using System;

    public class AccessTokenDTO : BaseModelContext<int>, IContainsError
    {
        public string Token { get; set; }

        public Guid UserId { get; set; }

        public Guid ApplicationId { get; set; }
    }
}
