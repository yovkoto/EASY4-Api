namespace Light.Easy.Web.Otelo.Domain.Model.Booking
{
    public enum EAutotopupType
    {
        TWICE_PER_MONTH,
        ONCE_PER_MONTH,
        EVERY_TWO_MONTHS,
        DAY_OF_MONTH,
        ACCOUNT_BALANCE
    }

    public class AutoTopup
    {
        public int Amount { get; set; }

        public EAutotopupType Type { get; set; }

        public int Trigger { get; set; }
    }
}
