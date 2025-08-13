namespace Light.Easy.Srg.Domain.Classes.DTO.External.Incoming
{
    using Light.Easy.Domain.Common.Enums;
    using System;
    using System.Dynamic;

    public class ProcessStep
    {
        public ERequestType Type { get; set; }

        public EActivationRequestStatus Status { get; set; }

        public string Name { get; set; }

        public DateTime? StartedFromUI { get; set; }
        public DateTime? ReceivedInUI { get; set; }
        public string UiUpdate { get; set; }

        public string Message { get; set; }

        public string RequestUniqueId { get; set; }

        public bool ForAll { get; set; }

        public string BrandKey { get; set; }

        public int RequestId { get; set; }

        public ExpandoObject Data { get; set; }

        public ExpandoObject Request { get; set; }
    }
}
