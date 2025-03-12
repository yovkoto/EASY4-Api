namespace Light.Easy.Web.Otelo.Domain.Enums
{
    public enum EPromotionContext
    {
        registerMember,
        incentiveContract,
        renewContract,
        changeTarif,
        renewContractAndChangeTarif,
        historic,

        /// <summary>
        /// Added for https://lightds.atlassian.net/browse/EO-5274
        /// </summary>
        friend
    }

    public enum EPromotionType
    {
        bookable,
        implicito,
        inclusive
    }

    public enum EIncentiveType
    {
        credit,
        volume,
        service,
        other
    }

    public enum EActivationTime
    {
        now,
        future
    }

    public enum EIncentiveCreditType
    {
        connection_fee,
        basic_fee,
        article_one_time_payment,
        article_monthly_fee,
        option_one_time_fee,
        option_basic_fee,
        starter_kit_price,
        one_time_credit,
        hw_one_time_credit
    }

    public enum EIncentiveCreditTargetEntityType
    {
        tariff,
        article,
        tariff_option,
        starter_kit
    }

    public enum EIncentiveTargetType
    {
        connection_fee,
        onetime_fee,
        basic_fee,
        data,
        sms,
        voice,
        smsAndVoice,
        techStandard
    }

    public enum EIncentiveCreditFeeType
    {
        one_time_fee,
        monthly_fee
    }

    public enum EIncentiveUnitType
    {
        MB,
        GB,
        MINUTE,
        QUANTITY
    }
}
