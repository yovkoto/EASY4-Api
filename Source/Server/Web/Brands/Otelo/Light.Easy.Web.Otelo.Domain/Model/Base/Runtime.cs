namespace Light.Easy.Web.Otelo.Domain.Model.Base
{
    public enum ERuntimeUnit
    { 
        hour, month, year
    }

    public class Runtime
    {
        public int amount { get; set; }


        public ERuntimeUnit unit { get; set; }
    }
}
