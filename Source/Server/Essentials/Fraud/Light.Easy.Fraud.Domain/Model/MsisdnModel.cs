namespace Light.Easy.Fraud.Domain.Model
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Fraud.Domain.Mongo;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class MsisdnModel : FraudEntity, IHasMsisdn
    {
        public string Msisdn { get { return this.Username; } }

        public static readonly string BrandAll = "all";

        /// <summary>
        /// Will deliver uniqe mongo entity id e.g. void-vf-49123123.
        /// </summary>
        public new string Key
        {
            get
            {
                return $"{Defaults.DummyVoid}{FraudEntity.Separator}{MsisdnModel.BrandAll}{FraudEntity.Separator}{MsisdnHelper.ToGermanMobile(this.Username)}";
            }
        }
    }
}
