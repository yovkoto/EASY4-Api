namespace Light.Easy.Domain.Data
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Data.Base;

    public class Option : BaseEntityNameKeyActive<int>
    {
        public string OsfKey { get; set; }

        public int BrandId { get; set; }

        public int FamilyId { get; set; }

        public virtual Brand Brand { get; set; }

        public int Type { get; set; }

        public int Sort { get; set; }

        public int? ActivationFee { get; set; }

        public int? MonthlyFee { get; set; }

        public string AgeValidation { get; set; }

        public virtual OptionFamily Family { get; set; }

        public virtual ICollection<OptionExclude> ExcludesOptions { get; set; }

        public virtual ICollection<OptionExclude> ExcludedByOptions { get; set; }

        public virtual ICollection<OptionAction> OptionActions { get; set; }

        public virtual ICollection<OptionAction> OptionTargetActions { get; set; }

        public virtual ICollection<OptionRule> OptionRules { get; set; }

        public virtual ICollection<OptionGroup> OptionGroups { get; set; }

        // public virtual ICollection<OptionOptionGroup> OptionOptionGroups { get; set; }
        public IEnumerable<string> Excludes { get; set; }

        public ICollection<OptionProperty> Properties { get; set; }

        public int RetailChannelId { get; set; }

        public override int GetHashCode() => this.Id;

        public override bool Equals(object obj)
        {
            if (obj is Option opt)
            {
                return this.Id == opt.Id;
            }

            return false;
        }
    }

    public class BrandIdOptionCache
    {
        public int BrandId { get; set; }

        public List<Option> Options { get; set; }
    }

}
