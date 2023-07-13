namespace Light.Easy.Osf.Domain.getNBAModels
{
    using System.Collections.Generic;

    public class GetNBAResponseModel
    {
        public IEnumerable<object> tariffTips;
    }

    public class TariffTips
    {
        public List<string> Tipps { get; set; }
    }
}
