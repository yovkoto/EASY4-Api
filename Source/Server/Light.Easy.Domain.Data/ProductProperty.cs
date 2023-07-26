namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;

    public class ProductProperty : PropertyBase, IPropertyObject
    {
        public virtual PropertyType Property { get; set; }

        public virtual Product Product { get; set; }

        public int ProductId { get; set; }

        public int ParentId
        {
            get { return this.ProductId; }
        }
    }

    public class OptionProperty : PropertyBase, IPropertyObject
    {
        public virtual PropertyType Property { get; set; }

        public virtual Option Option { get; set; }

        public int OptionId { get; set; }

        public int ParentId
        {
            get { return this.OptionId; }
        }
    }

    public class HardwareProperty : PropertyBase, IPropertyObject
    {
        public virtual PropertyType Property { get; set; }

        public virtual Hardware Hardware { get; set; }

        public int HardwareId { get; set; }

        public int ParentId
        {
            get { return this.HardwareId; }
        }
    }

    public abstract class PropertyBase : BaseEntity<int>
    {
        public int PropertyId { get; set; }

        public string Value { get; set; }
    }

    public interface IPropertyObject
    {
        public abstract int ParentId { get; }

        public int PropertyId { get; set; }

        public string Value { get; set; }
    }
}
