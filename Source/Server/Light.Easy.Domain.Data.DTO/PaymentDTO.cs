using Light.Easy.Domain.Common.Interfaces;
using Light.Easy.Domain.Data.DTO.Base;
using Light.Easy.Domain.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Data.DTO
{
    public class PaymentDTO : BaseModelContext<string>, IContainsError
    {
    }
}
