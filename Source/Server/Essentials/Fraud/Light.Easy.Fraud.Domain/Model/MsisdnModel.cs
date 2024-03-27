namespace Light.Easy.Fraud.Domain.Model
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Fraud.Domain.Mongo;

    public class MsisdnModel : FraudEntity, IHasMsisdn
    {
        public string Msisdn { get { return this.Username; } }
    }
}
