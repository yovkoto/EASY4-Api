namespace Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses.Availability
{
    using System.Collections.Generic;

    public class Combination
    {
        public string AccessSupplier { get; set; }
        public string AvailabilityIndicator { get; set; }
        public string SalesPhase { get; set; }
        public Dictionary<string, CombinationField> Fields { get; set; }
    }
}
