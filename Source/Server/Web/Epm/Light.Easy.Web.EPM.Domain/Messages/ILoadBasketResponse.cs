namespace Light.Easy.Web.EPM.Domain.Messages
{
    using System;
    using Light.Easy.Domain.Data.DTO;

    public interface ILoadBasketResponse
    {
        Guid CorrelationId { get; set; }

        ProductDTO[] Products { get; set; }
    }
}
