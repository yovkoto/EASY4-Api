namespace Light.Easy.Osf.Domain.Entities.Nba
{
    using System.Collections.Generic;

    public class NbaResult
    {
        public string OrderId { get; set; }

        public string Outcome { get; set; }

        public List<NbaRankedResult> RankedResults { get; set; }
    }
}
