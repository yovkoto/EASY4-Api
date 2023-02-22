namespace Light.Easy.Web.Am.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System;

    public class AccessToken : BaseEntity<int>
    {
        public string Token { get; set; }

        public Guid UserId { get; set; }
        public virtual User User { get; set; }

        public Guid ApplicationId { get; set; }
        public virtual ApplicationType Application { get; set; }
    }
}
