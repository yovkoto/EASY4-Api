namespace Light.Easy.Domain.Shared.Error
{
    using System;
    using System.Net;
    using System.Text;
    using Light.Easy.Domain.Common.Models;
    using MongoDB.Bson.Serialization.Serializers;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    public class EasyException : Exception
    {
        // Default empty ctor for json deserialization.
        public EasyException()
        {
            this.ErrorCode = ErrorCodes.Internal.UnknownError; // kp fix -> in order code like this to work: throw new EasyException();
        }

        public EasyException(string code)
        {
            this.ErrorCode = code;
        }

        [JsonConstructor]
        public EasyException(string code, string message)
            : base(message)
        {
            this.ErrorCode = code;
        }

        public EasyException(
            HttpStatusCode httpStatus,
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
                this.ApiError = item as ApiError;

                // autyo append the code to error message so we can forward the original status.
                if (code.IndexOf("{") > 0)
                {
                    this.ErrorCode = string.Format(this.ErrorCode, this.ApiError.Status);
                }

                // ensure the error has status
                if (this.ApiError.Status == 0)
                {
                    this.ApiError.Status = this.GetStatusCodeFromException();
                }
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

        public ApiError ToApiError()
        {
            return new ApiError()
            {
                Status = this.GetStatusCodeFromException(),
                Detail = new ApiErrorDetail()
                {
                    Code = this.ErrorCode,
                    Text = this.Message
                }
            };
        }

        public object Item { get; set; }

        public object Info { get; set; }

        public string ErrorCode { get; set; }

        public override string Message => base.Message;

        public HttpStatusCode HttpStatus { get; set; }

        public new object InnerException { get; set; }

        public IApiError ApiError { get; set; }

        public static EasyException FromApi(ApiError apiError)
        {
            EasyException e = new EasyException(ErrorCodes.Internal.ApiError + apiError.Status)
            {
                ApiError = apiError
            };

            return e;
        }

        public static EasyException ParseFromApi(string data)
        {
            try
            {
                var a = JsonConvert.DeserializeObject<ApiError>(data);

                if (a != null)
                {
                    return EasyException.FromApi(a);
                }
            }
            catch (Exception)
            {
            }

            return new EasyException(ErrorCodes.Internal.UnknownError, data);
        }

        /// <summary>
        /// Will create an exception object with the support information in the detail property.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <param name="support">Support.</param>
        /// <returns>EasyException object.</returns>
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

                    // kp: fixed https://lightds.atlassian.net/browse/LDEV-1401
                    // Inner = this.InnerException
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
            sb.AppendLine($"ErrorCode: {this.ErrorCode}");
            if (this.ApiError != null)
            {
                sb.AppendLine($"ApiError: {this.ApiError}");
            }

            sb.AppendLine(base.ToString());

            return sb.ToString();
        }
    }
}
