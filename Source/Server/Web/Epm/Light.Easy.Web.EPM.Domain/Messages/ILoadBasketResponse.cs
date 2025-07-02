namespace Light.Easy.Web.EPM.Domain.Messages
{
    using Light.Easy.Domain.Data.DTO;
    using System;

    public interface ILoadBasketResponse
    {
        Guid CorrelationId { get; set; }

        ProductDTO[] Products { get; set; }
    }
}
