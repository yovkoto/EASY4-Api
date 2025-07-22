namespace Light.Easy.Web.AM.Domain.Filter
{
    using Light.Easy.Domain.Shared.Models.Filter;
    using System;

    public class LinqUserFilterModel : ILinqFilterResponseModel
    {
        public Guid Id { get; set; }

        public string Username { get; set; }

        public string StatusCode { get; set; }

        public int TypeId { get; set; }
    }

    public class LinqUserFilterModelExtended
    {
        public Guid Id { get; set; }

        public string Void { get; set; }

        public string Username { get; set; }

        public string StatusCode { get; set; }

        public int StatusId { get; set; }

        public int TypeId { get; set; }
    }
}
