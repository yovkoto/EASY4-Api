namespace Light.Easy.Web.EPM.Domain
{
    using System.Collections.Generic;

    public class GetCmSupport
    {
        public List<OteloCmSupport> Otelo { get; set; }

        public List<CableCmSupport> Cable { get; set; }
    }
}
