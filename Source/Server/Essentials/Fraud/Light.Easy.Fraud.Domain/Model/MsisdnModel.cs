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
    }
}
