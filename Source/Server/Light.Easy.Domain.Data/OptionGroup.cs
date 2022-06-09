namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class OptionGroup : BaseEntityChanged<int>
    {
        public virtual Brand Brand { get; set; }

        public int? BrandId { get; set; }

        public virtual Product Product { get; set; }

        public int? ProductId { get; set; }

        public virtual Hardware Hardware { get; set; }

        public int? HardwareId { get; set; }

        public virtual Option Option { get; set; }

        public int? OptionId { get; set; }

        //public string Options { get; set; }
        //public virtual ICollection<Option> Options { get; set; }

        public virtual ICollection<OptionOptionGroup> OptionOptionGroups { get; set; }

        public int? TypeId { get; set; }

        public int? BusinesscaseId { get; set; }

        public int? ActivationTypeId { get; set; }

    }
}
