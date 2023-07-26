namespace Light.Easy.Cable.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Newtonsoft.Json;

    public class OrderResponseModel : CableBaseResponse, IApiResponse<OrderResponse>
    {
        public new OrderResponse Data { get; set; }
    }

    public class OrderResponse : BaseModelContext<string>, IContainsError
    {
        public class OrderResponseModelInner
        {
            public OrderResponseModelInnerCable cable { get; set; }

            public OrderResponseModelInnerDsl dsl { get; set; }
        }

        public class OrderResponseModelInnerCable
        {
            public string id { get; set; }
        }

        public class OrderResponseModelInnerDsl
        {
            public string id { get; set; }
        }

        public OrderResponseModelInner orders { get; set; }

        public static OrderResponseModel Parse(string data)
        {
            OrderResponseModel res = new OrderResponseModel();
            res = JsonConvert.DeserializeObject<OrderResponseModel>(data);
            return res;
        }
    }
}
