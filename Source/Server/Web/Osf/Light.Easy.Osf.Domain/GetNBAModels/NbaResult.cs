namespace Light.Easy.Osf.Domain.GetNBAModels
{
    using System.Collections.Generic;

    public class NbaResult
    {
        public string OrderID { get; set; }

        public string Outcome { get; set; }

        public List<RankedResultResponse> RankedResults { get; set; }
    }
}
