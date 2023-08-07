namespace Light.Easy.Web.AM.Domain
{
    using System;
    using Light.Easy.Web.Am.Domain;

    public class UserAccountFilter // : BaseEntityCreated<int>
    {
        public Guid UserId { get; set; }

        public int AccountFilterTypeId { get; set; }

        public string FilterValue { get; set; }

        public virtual AccountFilterType FilterType { get; set; }
    }
}
