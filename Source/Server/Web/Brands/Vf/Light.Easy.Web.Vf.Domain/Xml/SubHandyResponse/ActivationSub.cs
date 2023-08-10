namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("epm_act_sub")]
    public class ActivationSub : ActivationKeyName
    {
        [Column("brand_id")]
        public int BrandId { get; set; }

        [Column("activation_fee")]
        public int? ActivationFee { get; set; }

        [Column("monthly_fee")]
        public int? MonthlyFee { get; set; }

        [NotMapped]
        public bool Selected { get; set; }

        [NotMapped]
        public int ProductId { get; set; }

        [NotMapped]
        public int Ultracard { get; set; }

        [NotMapped]
        public int ProductSubId { get; set; }

        [NotMapped]
        public int BusinessCaseId { get; set; }

        [NotMapped]
        public int ActivationTypeId { get; set; }

        [Column("sort")]
        public int Sort { get; set; }

        [Column("model")]
        public string Model { get; set; }

        [Column("l_key_necessary")]
        public int? KeyNecessary { get; set; }

        [NotMapped]
        public Dictionary<string, string> Properties { get; set; } = new Dictionary<string, string>();

        public Sub ForUI()
        {
            var s = new Sub()
            {
                id = this.Key,
                name = this.Name,
                activationFee = this.ActivationFee.HasValue ? Fee.FromValue(this.ActivationFee.Value, EFeeValueType.add) : null,
                monthlyFee = this.MonthlyFee.HasValue ? Fee.FromValue(this.MonthlyFee.Value, EFeeValueType.add) : null,
                model = this.Model,
                sort = this.Sort,
                keyNecessary = this.KeyNecessary
            };

            if (!string.IsNullOrEmpty(this.Model))
            {
                Dictionary<string, Dictionary<string, string>> prop = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, string>>>(this.Model);

                if (prop.ContainsKey(PropertyKeys.ProductUI))
                {
                    var pp = prop[PropertyKeys.ProductUI];
                    if (pp.ContainsKey(UIProperties.UIName) && !string.IsNullOrEmpty(pp[UIProperties.UIName]))
                        s.name = pp[UIProperties.UIName];
                    if (pp.ContainsKey(UIProperties.UITooltip) && !string.IsNullOrEmpty(pp[UIProperties.UITooltip]))
                        s.tooltip = pp[UIProperties.UITooltip];
                    if (pp.ContainsKey(UIProperties.UIExtra) && !string.IsNullOrEmpty(pp[UIProperties.UIExtra]))
                        s.tooltipExtra = pp[UIProperties.UIExtra];
                }

                s.properties = prop;
            }
            else
                s.properties = PropertyKeys.EmptyProductUI;

            return s;
        }
    }
}
