using System;
using System.Collections.Generic;
using System.Text;
using static Light.Easy.Domain.Shared.Constants;

namespace Light.Easy.Domain.Shared.Error
{
    public class EasyException : Exception
    {
        public object Item { get; set; }

        public string ErrorCode { get; set; }

        public new Exception InnerException { get; set; }

        public EasyException(Exception err) {
            this.ErrorCode = ErrorCodes.Internal.UnknownError;

            this.InnerException = err;
        }

        public EasyException(string code) {
            this.ErrorCode = code;
        }

        public EasyException(string code, object item) : this(code) {
            this.Item = item;
        }
    }
}
