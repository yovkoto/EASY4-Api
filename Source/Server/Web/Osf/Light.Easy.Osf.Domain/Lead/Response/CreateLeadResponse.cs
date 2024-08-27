namespace Light.Easy.Osf.Domain.Lead.Response
{
    using System.Collections.Generic;

    public class CreateLeadResponse
    {
        public string Id { get; set; }

        public bool Success { get; set; }

        public List<string> Errors { get; set; }
    }
}
