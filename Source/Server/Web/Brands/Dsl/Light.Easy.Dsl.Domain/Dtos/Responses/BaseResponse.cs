namespace Light.Easy.Dsl.Domain.Dtos.Responses
{
    public abstract class BaseResponse
    {
        public string OrderId { get; set; }

        public string Error { get; set; }

        public string ErrorCode { get; set; }
    }
}
