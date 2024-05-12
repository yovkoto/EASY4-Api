namespace Light.Easy.Domain.Common.Interfaces
{
    using System;

    public interface IOperationOffspring
    {
        Guid OperationId { get; set; }
    }

    public interface IBusCorrelation
    {
        Guid CorrelationId { get; set; }
    }
}
