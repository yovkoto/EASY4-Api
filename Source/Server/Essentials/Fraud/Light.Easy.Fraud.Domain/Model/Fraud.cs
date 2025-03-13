namespace Light.Easy.Fraud.Domain.Model
{
    public class Fraud
    {
        public FraudBase Tan { get; set; }

        public FraudBase Password { get; set; }

        public FraudBase ServicePin { get; set; }
    }
}
