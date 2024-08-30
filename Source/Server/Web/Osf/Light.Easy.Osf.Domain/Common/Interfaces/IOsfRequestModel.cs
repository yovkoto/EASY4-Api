namespace Light.Easy.Osf.Domain.Common.Interfaces
{
    using System;

    public interface IOsfRequestModel
    {
        // use operationID as correlationId for identity of api/call requst for tracing info
        // public string correlationId { get; set; }
        // string correlationId { get; set; }
        string Originator { get; set; }

        Guid OperationId { get; set; }

        Guid? ParentOperationId { get; set; }

        bool SkipOsfProperties { get; set; }
    }
}
