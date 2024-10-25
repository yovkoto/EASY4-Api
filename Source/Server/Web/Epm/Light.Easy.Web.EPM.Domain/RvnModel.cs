namespace Light.Easy.Web.EPM.Domain
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Data;

    public class RvnModel
    {
        public List<BusinessRvn> Rvn { get; set; }

        public List<BusinessRvnProduct> Products { get; set; }
    }
}
