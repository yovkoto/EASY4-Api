namespace Light.Easy.Cable.Domain.Request
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class MarketabilityRequest : CableBaseRequest
    {
        public MarketabilityRequest(OperationContext context)
        {
            var model = context.Model as Light.Easy.Cable.Domain.Model.Address;
            this.Operation = context;
            //this.Url = $"/marketability?addressId={model.addressId}";
            //this.Url = $"/marketability/addressId={model.addressId}";
            this.Url = $"/marketability/{model.addressId}";

        }
    }
}
