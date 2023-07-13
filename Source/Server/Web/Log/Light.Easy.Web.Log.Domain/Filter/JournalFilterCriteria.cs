namespace Light.Easy.Web.Log.Domain.Filter
{
    using Light.Easy.Domain.Shared.Models;

    public class JournalFilterCriteria : FilterCriteriaPagination
    {
        public int Type { get; set; }
    }
}
