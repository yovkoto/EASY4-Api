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
}
