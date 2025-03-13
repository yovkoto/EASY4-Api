namespace Light.Easy.Fraud.Domain.Model
{
    using Light.Easy.Domain.Common.Enums;

    public class TryBlockModel
    {
        public const int ThresholdBlock = 3;

        public ActivationCustomerModel Customer { get; set; }

        public string Brand { get; set; }

        public EFraudBaseType FraudBaseType { get; set; }
    }
}
