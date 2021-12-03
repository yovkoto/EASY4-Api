namespace Light.Easy.Osf.Domain.Common.Interfaces
{
    using System;

    public interface IOsfRequestModelWithOperationId : IOsfRequestModel
    {
        public Guid operationId { get; set; }

        public Guid? parentOperationId { get; set; }
    }
}