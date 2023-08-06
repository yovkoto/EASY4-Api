namespace Light.Easy.Domain.Shared.Error
{
    using System;
    using System.Net;
    using System.Text;
    using Light.Easy.Domain.Common.Models;
    using static Light.Easy.Domain.Common.Constants;

    public class EasyException : Exception
    {
        public object Item { get; set; }

        public object Info { get; set; }

        public string ErrorCode { get; set; }

        public System.Net.HttpStatusCode HttpStatus { get; set; }

        public new object InnerException { get; set; }

        public IApiError ApiError { get; set; }

        public IApiError GetError()
        {
            if (this.ApiError != null)
            {
                return this.ApiError;
            }
            else
            {
                var res = new ApiError()
                {
                    Status = (int)(this.HttpStatus == System.Net.HttpStatusCode.Continue ? System.Net.HttpStatusCode.InternalServerError : this.HttpStatus),
                    Title = this.Message,
                    Detail = new ApiErrorDetail()
                    {
                        Code = this.ErrorCode
                    },
                    Inner = this.InnerException
                };

                if (this.ErrorCode != null && this.ErrorCode.Contains("-"))
                {
                    res.Status = int.Parse(this.ErrorCode.Split('-')[1]);
                }

                return res;
            }
        }

        public int GetHttpStatus()
        {
            if (this.ApiError == null)
            {
                this.ApiError = this.GetError();
            }

            if (this.ApiError != null)
            {
                return this.ApiError.Status;
            }

            return (int)HttpStatusCode.InternalServerError;
        }

        public EasyException(Exception err)
        {
            this.ErrorCode = ErrorCodes.Internal.UnknownError;

            this.InnerException = err;
        }

        public EasyException(Exception err, string code)
        {
            this.ErrorCode = code;

            this.InnerException = err;
        }

        public static EasyException FromApi(ApiError apiError)
        {
            EasyException e = new EasyException(ErrorCodes.Internal.ApiError + apiError.Status);

            e.ApiError = apiError;

            return e;
        }

        /// <summary>
        /// Will create an exception object with the support information in the detail property
        /// </summary>
        /// <param name="code"></param>
        /// <param name="support"></param>
        /// <returns></returns>
        public static EasyException WithSupport(string code, object support)
        {
            EasyException e = new EasyException(code);

            e.ApiError = new ApiError()
            {
                Status = e.GetStatusCodeFromException(),
                Detail = new ApiErrorDetail()
                {
                    Code = code,
                    Support = support
                }
            };

            return e;
        }

        public EasyException(string code)
        {
            this.ErrorCode = code;
        }

        public EasyException(string code, string message)
            : base(message)
        {
            this.ErrorCode = code;
        }

        public EasyException(
            System.Net.HttpStatusCode httpStatus,
            string code,
            string message)
            : this(code, message)
        {
            this.HttpStatus = httpStatus;

            this.ErrorCode = code;
        }

        public EasyException(string code, object item)
            : this(code)
        {
            this.Item = item;

            if (item != null && item is ApiError)
            {
                this.ApiError = (item as ApiError);
            }

            if (item is Exception)
            {
                this.InnerException = item;
            }
        }

        public EasyException(string code, EasyException exception)
            : this(code)
        {
            this.InnerException = exception;
            this.ApiError = exception.ApiError;
        }

        public int GetStatusCodeFromException()
        {
            if (this.ErrorCode.IndexOf("-") > 0)
            {
                var sa = this.ErrorCode.Split('-');
                if (sa.Length > 0)
                {
                    return int.Parse(sa[1]);
                }
            }

            return (int)HttpStatusCode.InternalServerError;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"ErrorCode: { this.ErrorCode}");
            if (this.ApiError != null)
            {
                sb.AppendLine($"ApiError: {this.ApiError}");
            }

            sb.AppendLine(base.ToString());

            return sb.ToString();
        }
    }
}
