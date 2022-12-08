using System.Collections.Generic;

namespace Light.Easy.Maps.BusinessLogic.Models.Responses.Json
{
    public class FindPlaceJsonResponse : BaseGoogleJsonResponse
    {
        public FindPlaceJsonResponse()
        {
            this.Candidates = new List<FindPlaceJsonCandidate>();
        }

        public List<FindPlaceJsonCandidate> Candidates { get; set; }
    }
}
