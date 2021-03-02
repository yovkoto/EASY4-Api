namespace Light.Easy.Brand.Abstractions
{
    using Light.Easy.Domain.Common.Models;

    public interface IApiResponse<T>
    {
        T data { get; set; }

        ApiError error { get; set; }

        bool ok { get; set; }
    }
}
