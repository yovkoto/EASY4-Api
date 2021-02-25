namespace Light.Easy.Core.Api.Models
{
    using System.Collections.Generic;
    using System.Linq;

    public class ApiResponse<T> // TODO if you don't like it, delete it!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
    {
        public ApiResponse()
        {
        }

        public ApiResponse(T data)
        {
            this.Data = data;
        }

        public ApiResponse(IEnumerable<ApiError> errors)
        {
            if (errors == null || !errors.Any())
            {
                this.Errors = new List<ApiError> { new ApiError("ApiResponse", "Unknown error.") };
            }
            else
            {
                this.Errors = errors;
            }
        }

        public ApiResponse(ApiError error)
        {
            this.Errors = new List<ApiError> { error };
        }

        public IEnumerable<ApiError> Errors { get; set; }

        public T Data { get; set; }

        public bool IsOk => !this.Errors?.Any() ?? true;
    }

    public class ApiError
    {
        public ApiError()
        {
        }

        public ApiError(string item, string error)
        {
            this.Item = item;
            this.Error = error;
        }

        public string Item { get; set; }

        public string Error { get; set; }

        public override string ToString()
        {
            return $"{this.Item}: {this.Error}";
        }
    }

    public static class ApiResponseExtensions
    {
        public static ApiResponse<T> ToApiResponse<T>(this T data)
        {
            return new ApiResponse<T>(data);
        }
    }
}
