namespace Light.Easy.Domain.Data
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Data.Base;

    public class OptionFamily : BaseEntityName<int>
    {
        public int? Sort { get; set; }

        public string BrandId { get; set; }

        public ICollection<Option> Options { get; set; }
    }
}
