namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels
{
    using System;
    public enum EFeeValueType
    {
        undefined = 0,
        add = 1,
        substract = 2
    }

    [Serializable]
    public class Fee
    {
        public EFeeValueType type { get; set; }

        public double price { get; set; }

        public string unit { get; set; } = "€";

        public Fee() { }

        public Fee(double value) { this.price = value; }

        public double ToValue() => this.price;

        public int ToValueI() => (int)this.price;

        public static Fee GetEmpty() => new Fee()
        {
            price = 0,
            type = EFeeValueType.undefined
        };

        public static Fee FromValue(double value, EFeeValueType valueType = EFeeValueType.undefined) => new Fee()
        {
            price = value,
            type = valueType
        };
    }
}
