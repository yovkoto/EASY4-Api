using System;
using System.Runtime.Serialization;

namespace Light.Easy.Cable.BusinessLogic.Profiles
{
    [Serializable]
    internal class TrustlightException : Exception
    {
        private object serviceAddressProductMissing;
        private string v;

        public TrustlightException()
        {
        }

        public TrustlightException(string message) : base(message)
        {
        }

        public TrustlightException(object serviceAddressProductMissing, string v)
        {
            this.serviceAddressProductMissing = serviceAddressProductMissing;
            this.v = v;
        }

        public TrustlightException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected TrustlightException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}