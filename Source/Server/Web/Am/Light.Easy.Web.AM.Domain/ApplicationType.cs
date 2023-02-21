namespace Light.Easy.Web.Am.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System;

    public class ApplicationType : BaseEntityName<Guid>
    {
        public string Key { get; set; }
    }
}
