using Light.Easy.Web.Vf.Domain.Xml.Subhandy;

namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels
{
    using System;

    [Serializable()]
    public class AbfrageWunsch
    {
        public Kundendaten Kundendaten { get; set; }

        public Subhandydaten Subhandydaten { get; set; }

        public PartnerkarteUndZusatzdaten PartnerkarteUndZusatzdaten { get; set; }

        public Tarifliste Tarifliste { get; set; }
    }
}
