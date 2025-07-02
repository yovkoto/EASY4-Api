namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi
{
    using System;
    using System.Collections.Generic;

    [Serializable]
    public class CancellationModel
    {
        public bool vvlCancelable { get; set; }
        public bool twCancelable { get; set; }
        public bool bntCancelable { get; set; }
        public List<string> bntReasons { get; set; }
        public int cancellationTypeId { get; set; }
        public int cancellationSpecialTypeId { get; set; }
        public int reasonId { get; set; }
        public string reason { get; set; }
        public string employeeName { get; set; }
        public bool provisionRenounce { get; set; }
    }
}
