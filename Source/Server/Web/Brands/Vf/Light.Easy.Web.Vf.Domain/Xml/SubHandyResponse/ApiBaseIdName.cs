namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using System;
    
    [Serializable]
    public class ApiBaseId
    {
        public string id { get; set; }
    }

    [Serializable]
    public class ApiBaseIdName : ApiBaseId
    {
        public string name { get; set; }
    }
}
