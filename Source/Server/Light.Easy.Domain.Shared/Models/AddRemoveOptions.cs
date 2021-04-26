namespace Light.Easy.Domain.Shared.Models
{
    using System.Collections.Generic;

    public class AddRemoveOptions
    {
        public IEnumerable<string> add { get; set; }

        public IEnumerable<string> remove { get; set; }
    }
}
