namespace Light.Easy.Domain.Common.Enums
{
    public enum EServiceType
    {
        undefined = 0,
        option = 1,
        promotion = 2,
        inclusive = 3,
        optionVirtual = 4,

        /// <summary>
        /// used for unity bundles as options
        /// </summary>
        optionBundle = 8,
        oteloVoucher = 16,

        /// <summary>
        /// hidden in UI but added to selection
        /// </summary>
        inclusiveHidden = 5,

        /// <summary>
        /// specifically for adding +20 eur in case required number vf option is selected, auto remove upon EPOS, keep for CS
        /// </summary>
        wunschrufnummerOption = 6,

        /// <summary>
        /// when the service will be preselected in the UI but can be manually removed by the user (dsl only for now) , keep in EPOS keep in CS
        /// </summary>
        preselectedNotMandatory = 7,
        multisimBookingAlwaysAdd = 9,

        /// <summary>
        /// for otelo - if promo has this flag it will be added to contract.bookable services for existing customer
        /// </summary>
        promotionAsOption = 32
    }
}