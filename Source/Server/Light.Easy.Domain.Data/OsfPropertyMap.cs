namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using System.ComponentModel.DataAnnotations.Schema;

    public class OsfPropertyMap : BaseEntityCreatedChanged<int>
    {
        public string TargetId { get; set; }

        public int TargetTypeId { get; set; }

        public string SourceId { get; set; }

        public int SourceTypeId { get; set; }

        public int CsType { get; set; }

        public EOsfMapType TargetType
        {
            get { return (EOsfMapType)this.TargetTypeId; }
            set { this.TargetTypeId = (int)value; }
        }

        public EOsfMapType SourceType
        {
            get { return (EOsfMapType)this.SourceTypeId; }
            set { this.SourceTypeId = (int)value; }
        }

        public EOsfContractSummaryType ContractSummaryType
        {
            get { return (EOsfContractSummaryType)this.CsType; }
            set { this.CsType = (int)value; }
        }

        /// <summary>
        /// PriceArray for CS
        /// </summary>
        [NotMapped]
        public object Prices { get; set; }
    }

    public enum EOsfMapType
    {
        Undeined = 0, Product = 1, Option = 2, Promotion = 3 
    }

    public enum EOsfContractSummaryType
    {
        Undefined = 0,
        SetPrice = 1,
        Fee = 2,
        Bandwidth = 3,
        Discount = 4,
        OverwritePrice = 5
    }
}
