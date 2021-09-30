namespace Light.Easy.Osf.Domain.Common.Interfaces
{
    using Light.Easy.Domain.Shared.Utils;
    using System;
    using System.Collections.Generic;
    using System.Text;


    public interface IApiResponse
    {
        OsfErrorRequestModel Error { get; set; }
        bool Ok { get; set; }
        public object ActionResult { get; set; }
    }

    public class ApiResponse : NetResult, IApiResponse
    {
        public OsfErrorRequestModel Error { get; set; }
        public bool Ok { get; set; }
        public object ActionResult { get; set; }
    }
}
