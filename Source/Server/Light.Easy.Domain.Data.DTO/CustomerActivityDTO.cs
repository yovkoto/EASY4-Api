namespace Light.Easy.Domain.Data.DTO
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Enums;

    public class CustomerActivityDTO : CustomerNba
    {
        public string Name { get; set; }

        public bool Active { get; set; }

        public ECustomerActionType Type { get; set; }

        public ECustomerActionPurchase Purchase { get; set; }

        public DateTime PossibleFrom { get; set; }

        public EBusinessCase businessCase { get; set; }

        public List<ProductDTO> Products { get; set; }
    }

    public class CustomerNba
    {
        public int NbaId { get; set; }

        public string Product { get; set; }

        public string Sub { get; set; }

        // activation type
        public int at { get; set; }

        public List<string> services { get; set; }

        public string title { get; set; }

        public string uiHint { get; set; }

        public ENbaCategory category { get; set; }
    }

    public enum ENbaCategory
    {
        hot = 0,    // oragne
        high = 1,   // blue in easy3 trasnlation is made in easy4 based on commusionPointsValue 4
        low = 2,    // gray
        highEasy4 = 4,
        undefined = 999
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

    public enum ENbaSource
    {
        undefined = 0,
        XML = 1,
        DXL = 2,
        XSell = 4,
        DXLXSell = 6,
    }
}
