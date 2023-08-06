namespace Light.Easy.Osf.Domain.Common.Interfaces
{
    using System;

    public interface IOsfRequestModel
    {
        // use operationID as correlationId for identity of api/call requst for tracing info
        // public string correlationId { get; set; }
        // string correlationId { get; set; }

        string originator { get; set; }


        public Guid operationId { get; set; }

        public Guid? parentOperationId { get; set; }
    }
}
