namespace Light.Easy.Web.AM.Domain.Filter
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Light.Easy.Domain.Shared.Models.Filter;

    public class LinqPortalAccessFilterModel : ILinqFilterResponseModel
    {
        public int Id { get; set; }

        public DateTime HourFrom { get; set; }

        public DateTime HourTo { get; set; }

        public DateTime DateFrom { get; set; }

        public DateTime DateTo { get; set; }

        public string Void { get; set; }
    }
}
