namespace Light.Easy.Domain.Common.Enums
{
    public enum EEasy3LogicalBusinessCasesForCS
    {
        undefined = 0,
        crosseling = 1,
        contractExtensionWithCurrentTariff = 2,
        contractExtensionWithNewTariff = 3,
        vodafoneBookService = 4,
        partnerCardRelatedCases = 5, //this will include partnercard act, partnercard portation, dc chnage in partnercard area
        newActivationRelatedCases = 6 // this will include activation, portation,dc change
    }
}
