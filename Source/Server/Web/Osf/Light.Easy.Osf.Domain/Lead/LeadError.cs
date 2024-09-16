namespace Light.Easy.Osf.Domain.Lead
{
    using System.Collections.Generic;

    public class LeadError
    {
        public string Message { get; set; }

        public string ErrorCode { get; set; }

        public List<string> Fields { get; set; }
    }
}
