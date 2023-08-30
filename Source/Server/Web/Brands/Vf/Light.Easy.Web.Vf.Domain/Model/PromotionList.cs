namespace Light.Easy.Web.Vf.Domain.Model
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Security;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class PromotionList : OperationResponse, IContainsError, IEasyCompatible
    {
        [JsonProperty("bookable_promotions")]
        public List<Promotion> Bookable { get; set; }

        [JsonProperty("inclusive_promotions")]
        public List<Promotion> Inclusive { get; set; }

        [JsonProperty("implicit_promotions")]
        public List<Promotion> Implicito { get; set; }

        [JsonProperty("removed_by_segment_check")]
        public List<string> RemovedBySegmentCheck { get; set; }

        public object GetDataWithoutVaucher()
        {
            var res = new List<Promotion>();

            if (this.Bookable != null)
            {
                this.Bookable.ForEach(x => x.PromotionType = EPromotionType.bookable);
                res.AddRange(this.Bookable);
            }

            if (this.Inclusive != null)
            {
                this.Inclusive.ForEach(x => x.PromotionType = EPromotionType.inclusive);
                res.AddRange(this.Inclusive);
            }

            if (this.Implicito != null)
            {
                this.Implicito.ForEach(x => x.PromotionType = EPromotionType.implicito);
                res.AddRange(this.Implicito);
            }

            return res;
        }

        public object GetData()
        {
            if (this.RemovedBySegmentCheck != null)
            {
                var resVoucherCode = new List<string>();
                resVoucherCode = this.RemovedBySegmentCheck;
                return resVoucherCode;
            }

            return this.GetDataWithoutVaucher();
        }
    }
}
