namespace Light.Easy.Fraud.Domain.Model
{
    using Light.Easy.Domain.Common.Enums;

    public class TryBlockModel
    {
        public ActivationCustomerModel Customer { get; set; }

        public string Brand { get; set; }
    }
}
