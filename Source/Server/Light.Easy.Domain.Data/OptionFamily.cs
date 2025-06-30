namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using System.Collections.Generic;

    public class OptionFamily : BaseEntityName<int>
    {
        public int? Sort { get; set; }

        public string BrandId { get; set; }

        public ICollection<Option> Options { get; set; }
    }
}
