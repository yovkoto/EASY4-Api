namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Enums;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;

    public class CustomerActivityDTO : CustomerNba
    {
        public string name { get; set; }

        public bool active { get; set; }

        public ECustomerActionType type { get; set; }

        public ECustomerActionPurchase purchase { get; set; }

        public DateTime possibleFrom { get; set; }

        public EBusinessCase bc { get; set; }

<<<<<<< HEAD
        public List<ProductDTO> products { get; set; }
=======
        public List<CustomerActionProduct> products { get; set; }
>>>>>>> 26f294362ef0d35a8b5a2980a4043e6f2d4ee2d6
    }

    //public class CustomerActionProduct
    //{
    //    public EBusinessCase bc { get; set; }

    //    public ECreditDebitType creditDebitType { get; set; }

    //    public bool hashw { get; set; }

    //    public string id { get; set; }

    //    public List<ActivationProductSubJson> subs { get; set; }
    //}

    //public class ActivationProductSubJson
    //{
    //    public string id { get; set; }

    //    [JsonProperty(PropertyName = "b")]
    //    public EBusinessCase businessCase { get; set; }

    //    [JsonProperty(PropertyName = "u")]
    //    public int ultracard { get; set; }

    //    [JsonProperty(PropertyName = "sl")]
    //    public List<ActivationProductSubServiceJson> services { get; set; }
    //}

    //public class ActivationProductSubServiceJson
    //{
    //    [JsonProperty(PropertyName = "id")]
    //    public string service_id { get; set; }

    //    [JsonProperty(PropertyName = "m", NullValueHandling = NullValueHandling.Ignore)]
    //    public int? mandatory { get; set; }

    //    [JsonProperty(PropertyName = "f", NullValueHandling = NullValueHandling.Ignore)]
    //    public FeeDTO fee { get; set; }
    //}

    public class CustomerNba
    {
        public int nbaId { get; set; }

        public string product { get; set; }

        public string sub { get; set; }

        //activation type
        public int at { get; set; }

        public List<string> services { get; set; }

        public string title { get; set; }

        public string uiHint { get; set; }

        public ENbaCategory category { get; set; }
    }

    public enum ENbaCategory
    {
        undefined = 0,
        high = 1,
        low = 2
    }

    public enum ECustomerActionType
    {
        undefined = 0,
        /// <summary>
        /// Vorzeitige VVL/TW
        /// </summary>
        ART = 1,
        /// <summary>
        /// Normale VVL/TW
        /// </summary>
        STD = 2
    }

    public enum ECustomerActionPurchase
    {
        undefined = 0,
        rot = 1,
        gelb = 2,
        gruen = 3,
        addedRuntime = 4
    }
}
