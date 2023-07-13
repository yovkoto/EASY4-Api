namespace Light.Easy.Web.Otelo.Domain.Model.Legacy
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;

    public class TerminateContractGet : IContainsError
    {
        public string Msisdn { get; set; }

        public List<TerminateContractReason> Reasons { get; set; }

        public EasyException Error { get; set; }

        public object Context { get; set; }

        public void AppendError(EasyException error)
        {
            if (this is IContainsError)
            {
                this.Error = error;
            }
            else
            {
                throw new ArgumentException("Object should implement " + typeof(IContainsError).ToString());
            }
        }
    }

    public class TerminateContractPut : IContainsError
    {
        public string Msisdn { get; set; }

        public TerminateContractReason Reason { get; set; }

        public EasyException Error { get; set; }

        public object Context { get; set; }

        public void AppendError(EasyException error)
        {
            if (this is IContainsError)
            {
                this.Error = error;
            }
            else
            {
                throw new ArgumentException("Object should implement " + typeof(IContainsError).ToString());
            }
        }
    }


    public class TerminateContractReason
    {
        public string TerminationReason { get; set; }

        public string TerminationComment { get; set; }

        public string Void { get; set; }
    }
}
