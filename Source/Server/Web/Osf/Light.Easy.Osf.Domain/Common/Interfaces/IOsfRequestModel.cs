using System;

namespace Light.Easy.Osf.Domain.Common.Interfaces
{
    public interface IOsfRequestModel
    {
        string correlationId { get; set; }

        string originator { get; set; }

        public Guid operationId { get; set; }

        public Guid? parentOperationId { get; set; }
    }
}
