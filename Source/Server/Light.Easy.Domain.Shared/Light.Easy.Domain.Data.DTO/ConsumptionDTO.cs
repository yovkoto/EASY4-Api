namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Data.DTO.Base;

    public class ConsumptionDTO : BaseModel<string>
    {
        public ConsumptionItem Sms { get; set; }

        public ConsumptionItem Voice { get; set; }

        public ConsumptionItem SmsAndVoice { get; set; }

        public ConsumptionItem Data { get; set; }
    }

    public class ConsumptionItem
    {
        public double Consumed { get; set; }

        public double Remaining { get; set; }

        public double Total { get; set; }

        public string Unit { get; set; }

        public string ExpirationDate { get; set; }
    }
}
