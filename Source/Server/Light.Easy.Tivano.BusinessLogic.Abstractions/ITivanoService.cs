namespace Light.Easy.Tivano.BusinessLogic.Abstractions
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Tivano.Domain.Response;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public interface ITivanoService : IBrandContainerService
    {
        AvailabilityProductsResponse GetAvailability(OperationContext context);
    }
}
