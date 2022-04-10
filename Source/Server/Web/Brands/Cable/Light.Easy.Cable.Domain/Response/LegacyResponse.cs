namespace Light.Easy.Cable.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Shared.Interfaces;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class LegacyResponse : CableBaseResponse, IApiResponse<LegacyResult>, ILegacyResponse
    {
        public new LegacyResult Data { get; set; }

        public void Set(string data)
        {
            this.Data = new LegacyResult() { 
                Raw = data
            };
        }

        public string Get() { return this.Data == null ? this.Data.Raw : null; }

        //public string Raw
        //{
        //    get
        //    {
        //        return this.Data != null ? this.Data.Raw : null;
        //    }
        //    set
        //    {
        //        if (this.Data == null)
        //            this.Data = new LegacyResult()
        //            {
        //                Raw = value
        //            };
        //        else
        //            this.Data.Raw = value;
        //    }
        //}
    }

    public class LegacyResult : BaseModelContext<string>, IContainsError, ILegacyData
    {
        public string Raw { get; set; }
    }
}
