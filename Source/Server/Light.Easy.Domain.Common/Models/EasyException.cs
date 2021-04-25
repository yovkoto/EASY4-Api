namespace Light.Easy.Domain.Shared.Error
{
    using Light.Easy.Domain.Common.Models;
    using System;
    using static Light.Easy.Domain.Common.Constants;

    public class EasyException : Exception
    {
        public object item { get; set; }

        public string errorCode { get; set; }

        public System.Net.HttpStatusCode httpStatus { get; set; }

        public new object InnerException { get; set; }

        public ApiError apiError { get; set; }

        public ApiError GetError() {
            if (this.apiError != null)
                return this.apiError;
            else
            {
                return new ApiError()
                {
                    Status = (int) (httpStatus == System.Net.HttpStatusCode.Continue ? System.Net.HttpStatusCode.InternalServerError : httpStatus),
                    Title = this.Message,
                    Detail = new ApiErrorDetail() 
                    { 
                        Code = this.errorCode
                    }
                };
            }
        }

        public EasyException(Exception err)
        {
            this.errorCode = ErrorCodes.Internal.UnknownError;

            this.InnerException = err;
        }

        public static EasyException FromApi(ApiError apiError)
        {
            EasyException e = new EasyException(ErrorCodes.Internal.ApiError + apiError.Status);

            e.apiError = apiError;

            return e;
        }

        public EasyException(string code)
        {
            this.errorCode = code;
        }

        public EasyException(string code, string message) : base(message)
        {
            this.errorCode = code;
        }

        public EasyException(System.Net.HttpStatusCode httpStatus, 
            string code,
            string message) : this(code, message)
        {
            this.httpStatus = httpStatus;

            this.errorCode = code;
        }

        public EasyException(string code, object item) : this(code)
        {
            this.item = item;
        }

        public EasyException(string code, EasyException exception) : this(code)
        {
            this.InnerException = exception;
        }
    }
}
