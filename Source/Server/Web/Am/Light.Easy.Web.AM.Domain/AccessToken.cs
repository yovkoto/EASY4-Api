namespace Light.Easy.Web.Am.Domain
{
    using System;
    using Light.Easy.Domain.Data.Base;

    public class AccessToken : BaseEntity<int>
    {
        public string Token { get; set; }

        public Guid? UserId { get; set; }

        public virtual User User { get; set; }

        public string AccountId { get; set; }

        public virtual Account Account { get; set; }

        public Guid ApplicationId { get; set; }

        public virtual ApplicationType Application { get; set; }
    }
}
