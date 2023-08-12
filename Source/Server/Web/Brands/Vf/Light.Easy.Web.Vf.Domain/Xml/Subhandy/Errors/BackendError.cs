namespace Light.Easy.Web.Vf.Domain.Xml.Subhandy.Errors
{
    using System;

    [Serializable]
    public class BackendError
    {
        public string errorNumber { get; set; }
        public string errorText { get; set; }

        public override string ToString()
        {
            return string.Format("{0} ({1})", this.errorText, this.errorNumber);
        }
    }
}
