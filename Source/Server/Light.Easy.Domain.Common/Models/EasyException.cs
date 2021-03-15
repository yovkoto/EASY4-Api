namespace Light.Easy.Domain.Shared.Error
{
    using Light.Easy.Domain.Common.Models;
    using System;
    using static Light.Easy.Domain.Common.Constants;

    public class EasyException : Exception
    {
        public object Item { get; set; }

        public string ErrorCode { get; set; }

        public new object InnerException { get; set; }

        public ApiError apiError { get; set; }

        public EasyException(Exception err)
        {
            this.ErrorCode = ErrorCodes.Internal.UnknownError;

            this.InnerException = err;
        }

        public static EasyException FromApi(ApiError apiError)
        {
            EasyException e = new EasyException(ErrorCodes.Internal.ApiError + apiError.status);

            e.apiError = apiError;

            return e;
        }

        public EasyException(string code)
        {
            this.ErrorCode = code;
        }

        public EasyException(string code, object item) : this(code)
        {
            this.Item = item;
        }

        public EasyException(string code, EasyException exception) : this(code)
        {
            this.InnerException = exception;
        }
    }
}
