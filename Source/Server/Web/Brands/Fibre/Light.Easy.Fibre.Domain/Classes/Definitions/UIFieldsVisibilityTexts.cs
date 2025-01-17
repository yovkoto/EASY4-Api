namespace Light.Easy.Fibre.Domain.Classes.Definitions
{
    using Light.Easy.Fibre.Domain.Enumerations;
    using System.Collections.Generic;

    public static class UIFieldsVisibilityTexts
    {
        public static readonly Dictionary<string, UIFieldVisibilityTypes> VisibilityTexts
            = new Dictionary<string, UIFieldVisibilityTypes>()
            {
                { "No entry allowed", UIFieldVisibilityTypes.Disabled },
                { "Allowed", UIFieldVisibilityTypes.Optional },
                { "Mandatory", UIFieldVisibilityTypes.Mandatory }
            };
    }
}
