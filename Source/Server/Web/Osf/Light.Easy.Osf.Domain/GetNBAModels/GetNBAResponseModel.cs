namespace Light.Easy.Osf.Domain.getNBAModels
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class GetNBAResponseModel
    {
        public IEnumerable<object> tariffTips;
    }

    public class TariffTips
    {
        public List<string> Tipps { get; set; }
    }
}
