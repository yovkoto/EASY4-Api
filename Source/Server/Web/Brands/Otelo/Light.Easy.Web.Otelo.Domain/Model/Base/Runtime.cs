namespace Light.Easy.Web.Otelo.Domain.Model.Base
{
    public enum ERuntimeUnit
    {
        minute,
        day,
        hour,
        month,
        year
    }

    public class Runtime
    {
        public int Amount { get; set; }


        public ERuntimeUnit Unit { get; set; }
    }
}
