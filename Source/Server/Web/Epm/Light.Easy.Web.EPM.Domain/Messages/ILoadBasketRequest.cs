using Light.Easy.ContractSummary.Domain;
using Light.Easy.Domain.Shared.Models;
using Light.Easy.Models.DTO.Booking;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.EPM.Domain.Messages
{
    public interface ILoadBasketRequest
    {
        Guid CorrelationId { get; set; }
        CsOrder Context { get; set; }
    }
}
