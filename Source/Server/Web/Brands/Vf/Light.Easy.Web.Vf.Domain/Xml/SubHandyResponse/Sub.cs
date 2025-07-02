namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels.Constants;
    using System;
    using System.Collections.Generic;

    [Serializable]
    public class Sub : ApiBaseIdName
    {
        public Fee activationFee { get; set; }

        public Fee monthlyFee { get; set; }

        public DateTime validFrom { get; set; }

        public DateTime? validTo { get; set; }

        public int sort { get; set; }

        public string tooltip { get; set; }
        public string tooltipExtra { get; set; }

        public string extra { get; set; }

        public string model { get; set; }

        public int? keyNecessary { get; set; }

        public bool NeedKeyToProduct()
        {
            if (this.keyNecessary.HasValue && this.keyNecessary.Value == 0)
                return false;

            return true;
        }

        public ESubOptions SubOptions
        {
            get
            {
                if (!this.keyNecessary.HasValue)
                    return ESubOptions.Undefined;
                else
                    return (ESubOptions)this.keyNecessary.Value;
            }
            set
            {
                this.keyNecessary = (int)value;
            }
        }

        public Dictionary<string, Dictionary<string, string>> properties { get; set; }

    }
}
