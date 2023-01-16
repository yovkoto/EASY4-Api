namespace Light.Easy.Web.Am.Domain.Filter
{
    using Light.Easy.Domain.Shared.Models;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class AccountFilterCriteria : FilterCriteria
    {
        public List<int> Regions { get; set; }
    }
}
