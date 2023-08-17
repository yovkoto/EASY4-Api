namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData
{
    using Light.Easy.Web.Vf.Domain.Xml.Subhandy.Errors;
    using System;

    [Serializable]
    public class CustomerGetResponseStatus
    {
        public CustomerDataFound customerDataFound { get; set; }

        public CustomerDataNotFound customerDataNotFound { get; set; }

        public BackendHint backendHint { get; set; }

        public Error error { get; set; }
    }
}
