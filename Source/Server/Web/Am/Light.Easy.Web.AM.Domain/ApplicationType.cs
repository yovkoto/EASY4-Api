namespace Light.Easy.Web.Am.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;

    public class ApplicationType : BaseEntityName<Guid>
    {
        public string Key { get; set; }

        public virtual ICollection<AccessIp> AccessIps { get; set; }

        public virtual ICollection<AccessToken> AccessTokens { get; set; }
    }
}
