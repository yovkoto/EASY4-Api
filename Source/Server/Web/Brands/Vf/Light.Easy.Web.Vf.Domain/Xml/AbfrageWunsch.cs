namespace Light.Easy.Web.Vf.Domain.Xml
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    [Serializable()]
    public class AbfrageWunsch
    {
        public Kundendaten Kundendaten { get; set; }

        public Subhandydaten Subhandydaten { get; set; }

        public PartnerkarteUndZusatzdaten PartnerkarteUndZusatzdaten { get; set; }

        public Tarifliste Tarifliste { get; set; }
    }
}
