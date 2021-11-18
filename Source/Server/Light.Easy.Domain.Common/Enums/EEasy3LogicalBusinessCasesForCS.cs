namespace Light.Easy.Domain.Common.Enums
{
    public enum EEasy3LogicalBusinessCasesForCS
    {
        undefined = 0,
        crosseling = 1, // loggedin from subhandy(existing customer) and u have selected a new contract to add ; example -> vf exsiting + dsl selected after availabilitycheck
        contractExtensionVodafone = 2, // the options here are two-> 1.continue with ur current tariff and continue with a new tariff
        contractExtensionWithTariffChangeVodafone = 3, // the option here is one , u select a new tariff
        vodafoneBookService = 4, // assign more services to ur exsiting contract
        partnerCardRelatedCasesVodafone = 5, //this will include partnercard act, partnercard portation, dc chnage in partnercard area
        newActivationRelatedCases = 6 // this will include activation, portation,dc change
    }
}
