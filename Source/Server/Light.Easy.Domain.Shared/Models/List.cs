namespace Light.Easy.Domain.Shared.Models
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class ListBase<T>
    {
        public T Id { get; set; }

        public string Name { get; set; }

        public bool? IsSelectable { get; set; }
    }

    public class ListBaseDesc<T> : ListBase<T>
    {
        public string Description { get; set; }
    }

    public class ListBaseDescFlag<T> : ListBaseDesc<T>
    {
        public int Flag { get; set; }
    }
}
