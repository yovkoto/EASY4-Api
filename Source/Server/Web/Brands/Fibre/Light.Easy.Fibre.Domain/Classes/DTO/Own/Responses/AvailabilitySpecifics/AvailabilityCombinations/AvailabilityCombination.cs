namespace Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses.AvailabilitySpecifics.AvailabilityCombinations
{
    using Light.Easy.Fibre.Domain.Enumerations;
    using System.Collections.Generic;

    public class AvailabilityCombination
    {
        public string AccessSupplier { get; set; }
        public string AvailabilityIndicator { get; set; }
        public string SalesPhase { get; set; }
        public OrderKinds OrderKind { get; set; }
        public string UIHint { get; set; }
        public Dictionary<string, CombinationField> Fields { get; set; }
    }
}
