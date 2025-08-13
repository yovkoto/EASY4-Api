namespace Light.Easy.Srg.Domain.Classes.DTO.External.Incoming
{
    using System.Collections.Generic;
    using System;
    using System.Dynamic;

    public class ProcessStatus
    {
        public Guid Id { get; set; }

        public List<ProcessStep> Steps { get; set; }

        public ExpandoObject ResponseObject { get; set; }

        public bool TanValidationRequired { get; set; }

        public bool IsPrinted { get; set; }

        public bool IsActivated { get; set; }

        public bool IsTimedout { get; set; }

        public bool AllReady { get; set; }

    }
}
