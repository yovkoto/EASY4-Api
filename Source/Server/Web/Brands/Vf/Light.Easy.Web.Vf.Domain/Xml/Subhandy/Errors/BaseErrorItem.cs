namespace Light.Easy.Web.Vf.Domain.Xml.Subhandy.Errors
{
    using System;

    [Serializable]
    public class BaseErrorItem
    {
        public string Fehlernummer { get; set; }

        public string Fehlertext { get; set; }

        public override string ToString()
        {
            return string.Format("{0} ({1})", this.Fehlertext, this.Fehlernummer);
        }
    }
}
