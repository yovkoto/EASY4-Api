namespace Light.Easy.Web.AM.Domain
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Web.Am.Domain;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class UserAccountFilter //: BaseEntityCreated<int>
    {
        public Guid UserId { get; set; }
        public int AccountFilterTypeId { get; set; }
        public string FilterValue { get; set; }

        public virtual AccountFilterType FilterType { get; set; }
    }
}
