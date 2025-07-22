namespace Light.Easy.Web.AM.Domain.Filter
{
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Domain.Enums;
    using System;

    public class LinqGroupFilterModel : ILinqFilterResponseModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public Guid ApplicationId { get; set; }

        public ApplicationType ApplicationType { get; set; }

        public EGroupType TypeId { get; set; }
    }
}
